using BP.Core.Foundation.Pooling;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace BP.MissileCommand
{
    public class PayloadLauncher : MonoBehaviour, ITerminationEffect, ISalvoCardConsumer
    {
        [SerializeField] private ParticleSystem psFX;

        private bool isTimingLaunch = false;
        private List<SalvoPlan> salvos = new();
        private ILaunchNotifier launchNotifier;

        public TerminationReason TriggerReason => TerminationReason.Intercepted;
        private float timeToLaunch;
        private float interval;

        #region lifecycle
        private void Awake()
        {
            launchNotifier = GetComponent<ILaunchNotifier>();
            launchNotifier.Launched += Activate;
        }

        private void OnDisable()
        {
            isTimingLaunch = false;
            interval = 0f;
            if (salvos != null) salvos.Clear();
        }
        #endregion

        public void InjectAmmoCard(ISalvoAmmo card)
        {
            if (card is not MinionCard) return;
            var minionCard = (MinionCard)card;

            salvos.Clear();
            if (minionCard.Salvos == null || minionCard.Salvos.Count == 0) return;

            
            salvos.AddRange(minionCard.Salvos);
            CalculateLaunchTimes(
                minionCard.LaunchSphere.Position,
                minionCard.TargetSphere.Position,
                minionCard.Speed,
                salvos.Count);

            //timeRemaining = minionCard.DeployTime;
            //payload = minionCard.Payload;
        }

        private void CalculateLaunchTimes(
            Vector3 start, 
            Vector3 target, 
            float speed,
            int count)
        {
            float travelTime = Vector3.Distance(start, target) / speed;
            interval = travelTime / (count + 1);
        }

        private void Activate()
        {
            isTimingLaunch = salvos.Count > 0;
            timeToLaunch = isTimingLaunch ? interval : 0f;
        }

        private void Update()
        {
            if (!isTimingLaunch) return;

            timeToLaunch -= Time.deltaTime;

            if(timeToLaunch <= 0f)
            {
                LaunchSalvo();
                if(salvos.Count == 0)
                {
                    isTimingLaunch = false;
                }
                else
                {

                    timeToLaunch = interval;
                }
            }
            
        }

        private void LaunchSalvo()
        {
            if (salvos == null || salvos.Count == 0) return;

            var salvo = salvos[0];
            salvos.RemoveAt(0);
            psFX.Emit(1);

            var pos = transform.position;
            salvo.PopulateMissileSubSalvoWithPosition(pos);
            //GlobalLauncher.LaunchMissileSubSalvo(salvo, true);
            GlobalLauncher.LaunchEnemySalvo(salvo);
        }

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            
            isTimingLaunch = false;
            timeToLaunch = 0f;

            if (salvos.Count > 0)
            {
                foreach(var salvo in salvos)
                {
                    GlobalLauncher.ReturnSalvoToEnemyQueue(salvo, true);
                }
            }

            salvos.Clear();
            
        }

        //private void ResetSplitter()
        //{
        //    isTimingLaunch = false;
        //    payload = null;
        //    timeToLaunch = 0f;
        //}
    }
}
