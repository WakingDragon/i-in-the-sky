using BP.Core.Foundation.Pooling;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

namespace BP.MissileCommand
{
    public class Splitter : MonoBehaviour, ITerminationEffect, ISalvoCardConsumer
    {
        [SerializeField] private ParticleSystem psFX;

        private bool isTimingSplit = false;
        private List<MissileCard> payload;
        private ILaunchNotifier launchNotifier;

        public TerminationReason TriggerReason => TerminationReason.Intercepted;
        private float timeRemaining;

        #region lifecycle
        private void Awake()
        {
            launchNotifier = GetComponent<ILaunchNotifier>();
            launchNotifier.Launched += Activate;
        }

        private void OnDisable()
        {
            isTimingSplit = false;
        }
        #endregion

        public void InjectAmmoCard(ISalvoAmmo card)
        {
            if (card is not SplitCard) return;
            var splitCard = (SplitCard)card;
            //Debug.Log($"Split got payload for {splitCard.PayloadCount}");
            if (splitCard.PayloadCount < 1) return;

            timeRemaining = splitCard.DeployTime;
            payload = splitCard.Payload;
        }

        private void Activate()
        {
            isTimingSplit = true;
        }

        private void Update()
        {
            if (!isTimingSplit) return;

            timeRemaining -= Time.deltaTime;

            if(timeRemaining <= 0f)
            {
                Split();
            }
            
        }

        private void Split()
        {
            var pending = payload;
            ResetSplitter();
            if (pending == null || pending.Count == 0) return;
            psFX.Emit(1);

            var pos = transform.position;
            var salvo = new SalvoPlan();
            salvo.PopulateMissileSubSalvoWithPosition(pending, pos);
            GlobalLauncher.LaunchSalvo(salvo, true);
        }

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            var pending = payload;
            ResetSplitter();
            if (pending == null || pending.Count == 0) return;

            var salvo = new SalvoPlan();
            salvo.PopulateMissileSubSalvoWithPosition(pending, Vector3.zero);
            GlobalLauncher.ReturnSalvoToEnemyQueue(salvo, true);
        }

        private void ResetSplitter()
        {
            isTimingSplit = false;
            payload = null;
            timeRemaining = 0f;
        }
    }
}
