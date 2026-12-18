using UnityEngine;
using System;

namespace BP.MissileCommand
{
    /// <summary>
    /// responsible for setup and breakdown, and runs the tick
    /// everything else should be punted to other classes
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        private bool isSetUp = false;
        private bool isEnabled = false; //game state says this should be running
        private EnemyLaunchZone zone;
        private AttackController attackControl;
        private BaseTargetsRegister targets;
        private WaveData currentWave;

        public void Enable() => isEnabled = true;
        public void Disable() => isEnabled = false;

        public void Initialise(
            EnemyLaunchZoneSettings newLaunchZoneSettings,
            BaseTargetsRegister newBaseRegister,
            AmmoStore newAmmoStore)
        {
            //launch area definer
            zone = new EnemyLaunchZone();
            zone.Initialise(newLaunchZoneSettings);

            //attack control
            attackControl = new AttackController();
            attackControl.Initialise(zone, newAmmoStore);
            targets = newBaseRegister;

            //set params
        }

        public void PrepareWave(WaveData waveData)
        {
            currentWave = waveData;
            attackControl.PrepareWave(
                waveData,
                targets);
            zone.PrepareWave(waveData.MaxMinionDepth);

            CheckReadiness();
        }

        #region tick + checks
        private void Update()
        {
            if (!isEnabled) return; 

            if (!isSetUp)
            {
                CheckReadiness();
                return;
            }

            attackControl.Tick(Time.deltaTime);
        }

        private void CheckReadiness()
        {
            if (HasTargets() && HasLaunchArea() && HasAttackWaves())
            {
                isSetUp = true;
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
