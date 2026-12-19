using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Inflicts damage on type T components where T is on same go as IDamagable
    /// </summary>
    public class AoeDamageDoer
    {
        private Dmg dmg;

        public AoeDamageDoer(Dmg dmg)
        {
            this.dmg = dmg;
        }

        public void DoDamage(GameObject target)
        {
            //do damage if there is a target
            if (target == null) return;

            var damagable = target.GetComponent<IDamagable>();
            if (damagable != null) damagable.TakeDamage(dmg);
        }
    }
}
