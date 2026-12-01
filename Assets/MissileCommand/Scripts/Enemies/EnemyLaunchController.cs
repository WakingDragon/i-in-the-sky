using System.Collections;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// This provides polling to ensure that the launch area is setup, which it provides to consumers
    /// it fetches the correct level and provides the level data and tick for enemy attacks
    /// Also checks there are bases to attack.
    /// </summary>
    public class EnemyLaunchController : MonoBehaviour
    {
        private bool isReady = false;

        [SerializeField]
        private float tickInterval = 0.2f;
        private float tickTimer = 0f;

        [SerializeField]
        private BaseTargetsSet targetsSet;

        [SerializeField]
        private AttackWaves attackWaves;

        private EnemyLaunchAreaDefiner launchAreaDefiner;
        private AttackWaveManager attackWaveManager;

        private void Awake()
        {
            launchAreaDefiner = GetComponent<EnemyLaunchAreaDefiner>();
            attackWaveManager = new AttackWaveManager();
        }

        private void Update()
        {
            if (!isReady)
            {
                CheckReadiness();
                return;
            }

            tickTimer += Time.deltaTime;
            if (tickTimer >= tickInterval)
            {
                tickTimer = 0f;
                attackWaveManager.Tick();
            }
        }

        #region readiness checks
        private void CheckReadiness()
        {
            if(HasTargets() && HasLaunchArea() && HasAttackWaves())
            {
                isReady = true;
            }
        }

        private bool HasTargets()
        {
            if (targetsSet == null || targetsSet.TargetCount == 0)
            {
                Debug.LogWarning("No targets assigned");
                return false;
            }
            return true;
        }

        private bool HasLaunchArea()
        {
            if (launchAreaDefiner == null)
            {
                Debug.LogWarning("No launch area definer assigned");
                return false;
            }
            if(launchAreaDefiner.IsReady == false)
            {
                launchAreaDefiner.DefineLaunchArea();
                return false;
            }
            return true;
        }

        private bool HasAttackWaves()
        {
            if (attackWaves == null)
            {
                Debug.LogWarning("No attack waves assigned");
                return false;
            }
            if (attackWaveManager.IsReady == false)
            {
                attackWaveManager.Setup(
                    attackWaves, 
                    launchAreaDefiner, 
                    targetsSet);
                return false;
            }
            return true;
        }

        #endregion
    }
}

