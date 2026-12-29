using UnityEngine;

namespace BP.MissileCommand
{
    public class HitTargetVFX : MonoBehaviour, ITerminationEffect
    {
        [SerializeField] private VFXData impactVFX;

        public TerminationReason TriggerReason => TerminationReason.TargetHit;

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            if (impactVFX != null)
            {
                impactVFX.Play(ctx.TargetSphere.Position, ClearupPool.T);
            }
        }        
    }
}
