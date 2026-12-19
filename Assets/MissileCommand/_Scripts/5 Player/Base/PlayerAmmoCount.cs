using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class PlayerAmmoCount
    {
        public int RemainingAmmo { get; private set; }

        public event Action<int> OnRemainingAmmoUpdated;
        public bool HasAmmo => RemainingAmmo > 0;

        public void SetNewWave(int newAmmo)
        {
            RemainingAmmo = newAmmo;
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
