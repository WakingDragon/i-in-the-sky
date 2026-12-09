using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace BP.MissileCommand
{
    /// <summary>
    /// responsible for setup and breakdown, and runs the tick
    /// everything else should be punted to other classes
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        private float tickInterval;
        private float tickTimer;
        private bool isReady = false;
        private bool isEnabled = false; //game state says this should be running
        private EnemyLaunchZone zone;
        private AttackController attackControl;
        private BaseTargetsRegister targets;
        private AttackWaves currentWave;

        public void Enable() => isEnabled = true;
        public void Disable() => isEnabled = false;

        public void Initialise(MasterAsset master) //just setup, no level params
        {
            //time
            tickInterval = master.TickInterval;
            tickTimer = 0f;

            //launch area definer
            zone = new EnemyLaunchZone();
            zone.Initialise(
                master.SideMargin,
                master.VerticalOffset,
                master.GameAreaZPosition
                );

            //attack control
            attackControl = new AttackController();
            attackControl.Initialise(zone);
            targets = master.BasesRegister;

            //set params
        }

        public void PrepareWave(AttackWaves wave)
        {
            currentWave = wave;
            attackControl.PrepareWave(
                wave,
                targets);

            CheckReadiness();
        }

        #region tick + checks
        private void Update()
        {
            if (!isEnabled) return; 

            if (!isReady)
            {
                CheckReadiness();
                return;
            }

            tickTimer += Time.deltaTime;
            if (tickTimer >= tickInterval)
            {
                tickTimer = 0f;
                attackControl.Tick();
            }
        }

        private void CheckReadiness()
        {
            if (HasTargets() && HasLaunchArea() && HasAttackWaves())
            {
                isReady = true;
            }
        }

        private bool HasTargets()
        {
            if (targets == null || targets.TargetCount == 0)
            {
                Debug.LogWarning("No targets assigned");
                return false;
            }
            return true;
        }

        private bool HasLaunchArea()
        {
            if (zone.IsReady) return true;
            
            Debug.LogWarning("Launch area not defined");
            return false;
        }

        private bool HasAttackWaves()
        {
            if (currentWave == null)
            {
                Debug.LogWarning("No attack wave assigned");
                return false;
            }
            if (attackControl.IsReady == false)
            {
                Debug.LogWarning("Attack control not ready");
                return false;
            }
            return true;
        }

        #endregion
    }
}
