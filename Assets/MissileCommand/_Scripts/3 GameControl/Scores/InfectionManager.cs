using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class InfectionManager
    {
        public int RareErfsCollected { get; private set; } = 0;
        public int RareErfsTarget { get; private set; } = 750;
        public float RareErfsProgress { get; private set; } = 0f;

        private WaveData wave;

        public event Action<float> OnPurgeChanged; //transmits the percentage of purge accomplished

        #region lifecycle
        public void Initialise()
        {
            AmmoEventBus.OnProjectileTerminated += OnProjectileIntercepted;
        }

        public void Shutdown()
        {
            AmmoEventBus.OnProjectileTerminated -= OnProjectileIntercepted;
        }

        public void StartNewGame(WaveData data)
        {
            wave = data;
            RareErfsCollected = 0;
            ChangeInfection(0);
        }

        public void StartNewWave(WaveData data)
        {
            wave = data;
        }
        #endregion

        #region purge logging
        private void OnProjectileIntercepted(TerminationContext ctx)
        {
            
            var type = ctx.Data.AmmoType;

            int change;
            switch (type)
            {
                case AmmoType.Missile:
                    change = wave.MissilePurge;
                    break;

                case AmmoType.Bomb:
                    change = wave.BombPurge;
                    break;

                case AmmoType.Minion:
                    change = wave.MinionPurge;
                    break;

                default:
                    change = wave.MissilePurge;
                    break;
            }
            
            ChangeInfection(change);
        }

        private void ChangeInfection(int change)
        {
            RareErfsCollected += change;
            RareErfsProgress = (float)RareErfsCollected / (float)RareErfsTarget;
            //Debug.Log($"{PurgePercentage}%");
            OnPurgeChanged?.Invoke(RareErfsProgress);
            //Debug.Log($"collected={RareErfsCollected},progress={RareErfsProgress}");
        }
        #endregion

        #region results
        public void UpdateWaveResult(WaveResult result)
        {
            //amount of infection purged
            result.RareErfs = RareErfsProgress;
        }
        #endregion
    }
}

