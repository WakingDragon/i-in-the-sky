using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// The enemywarhead inflicts dmg to a base IDamagable
    /// </summary>
    public class EnemyDamageInflictor : MonoBehaviour, ITerminationEffect 
    {
        public TerminationReason TriggerReason => TerminationReason.TargetHit;

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            var target = ctx.LiveTarget;
            if (target == null) return;
            var damagable = target.GameObject.GetComponent<IDamagable>();
            if (damagable != null) damagable.TakeDamage(ctx.Data.Damage);
        }
    }
}
