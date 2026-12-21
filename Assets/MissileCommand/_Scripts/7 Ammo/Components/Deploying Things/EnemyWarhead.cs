using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// The enemywarhead inflicts dmg to a base IDamagable
    /// </summary>
    public class EnemyWarhead : MonoBehaviour, IDetonator
    {
        
        public void Detonate(Dmg dmg, Vector3 pos, ITarget target = null)
        {
            //do damage if there is a target
            if (target == null) return;

            var damagable = target.GameObject.GetComponent<IDamagable>();
            if (damagable != null) damagable.TakeDamage(dmg);

            //brain issues the 'hit something' notice so vfx and sfx can happen
        }
    }
}
