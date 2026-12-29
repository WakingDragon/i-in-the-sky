using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseHealth : MonoBehaviour, IDamagable, IBaseHealthNotifier, IBaseSnapshotConsumer
    {
        private BaseUnitSnapshot snapshot;

        private float health => snapshot.Health;
        private float shield => snapshot.Shield;

        //IBaseHealthNotifier
        public BaseHealthState HealthState => snapshot.CurrentState();
        public event Action<BaseHealthState> OnHealthChanged;

        #region IDamagable
        public void TakeDamage(Dmg dmg)
        {
            CalculateImpact(dmg.Amount);

            GlobalFX.Shake(1.2f, .7f, 50);

            CheckForDeath();
        }
        #endregion

        #region snapshot integration
        public void SetHealth(float val) => snapshot.Health = val;
        public void SetShield(float val) => snapshot.SetShield(val);
        public void SetBaseUnitSnapshot(BaseUnitSnapshot newSnapshot)
        {
            if (snapshot != newSnapshot) snapshot = newSnapshot;
        }
        #endregion

        private void NotifyNewHealthState()
        {
            OnHealthChanged?.Invoke(HealthState);
        }

        private void CalculateImpact(float amount)
        {
            //just shield dmg
            if(shield > amount)
            {
                SetShield(shield-amount);
                //notify some fx e.g. throbbing shield
                return;
            }

            //shield destroyed
            if(shield > 0f && shield <= amount)
            {
                SetShield(0f);
                NotifyNewHealthState();
                //notify fx shield lost
                return;
            }

            //no shield so decrement health
            if(shield <= 0f)
            {
                SetHealth(health - amount);
                //notify health fx
                return;
            }

            //base destroyed handled by CheckForDeath
        }

        private void CheckForDeath()
        {
            if (health <= 0f)
            {
                SetHealth(0f);
                NotifyNewHealthState();
            }
        }
    }
}
