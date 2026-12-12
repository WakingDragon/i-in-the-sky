using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class PlayerArmoury
    {
        public int RemainingAmmo { get; private set; }

        public event Action<int> OnRemainingAmmoUpdated;
        public bool HasAmmo => RemainingAmmo > 0;
        private WaveData wave;

        public void SetNewWave(WaveData newWave)
        {
            wave = newWave;
            RemainingAmmo = wave.GetPlayerAmmo();
        }

        public void DecrementAmmo(int amt)
        {
            RemainingAmmo -= amt;
            OnRemainingAmmoUpdated?.Invoke(RemainingAmmo);
        }

        #region results
        public void UpdateWaveResult(WaveResult result)
        {
            result.RemainingAmmo = RemainingAmmo;
        }
        #endregion
    }
}
