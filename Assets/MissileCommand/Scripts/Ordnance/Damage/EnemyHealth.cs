using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class EnemyHealth : MonoBehaviour, IDamagable, IDestroyedNotifier
    {
        private float health = 10f;

        public event Action Destroyed;

        #region IDamagable
        public void TakeDamage(Dmg dmg)
        {
            CalculateImpact(dmg.Amount);
            CheckForDeath();
        }
        #endregion

        private void CalculateImpact(float amount)
        {
            health -= amount;
        }

        private void CheckForDeath()
        {
            if (health <= 0f)
            {
                health = 0f;
                Destroyed?.Invoke();
            }
        }
    }
}
