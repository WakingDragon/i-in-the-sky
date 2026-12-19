using System;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace BP.MissileCommand
{
    public class BaseHealth : MonoBehaviour, IDamagable, IBaseHealthNotifier
    {
        private float health = 100f;
        private float shield = 200f;

        //IBaseHealthNotifier
        public BaseHealthState HealthState { get; private set; }
        public event Action<BaseHealthState> HealthChanged;

        #region IDamagable
        public void TakeDamage(Dmg dmg)
        {
            CalculateImpact(dmg.Amount);

            GlobalFX.Shake(.7f, .4f, 30);

            CheckForDeath();
        }
        #endregion

        private void NotifyNewHealthState(BaseHealthState newState)
        {
            HealthState = newState;
            HealthChanged?.Invoke(HealthState);
        }

        private void CalculateImpact(float amount)
        {
            //just shield dmg
            if(shield > amount)
            {
                shield -= amount;
                //notify some fx e.g. throbbing shield
                return;
            }

            //shield destroyed
            if(shield > 0f && shield <= amount)
            {
                shield = 0f;
                NotifyNewHealthState(BaseHealthState.Unshielded);
                //notify fx shield lost
                return;
            }

            //no shield so decrement health
            if(shield <= 0f)
            {
                health -= amount;
                //notify health fx
                return;
            }

            //base destroyed handled by CheckForDeath
        }

        private void CheckForDeath()
        {
            if (health <= 0f)
            {
                health = 0f;
                NotifyNewHealthState(BaseHealthState.Ruined);
            }
        }
    }
}
