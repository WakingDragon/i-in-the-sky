using UnityEngine;

namespace BP.MissileCommand
{
    public class UpdateScoreOnInterception : MonoBehaviour, ITerminationEffect
    {
        public TerminationReason TriggerReason => TerminationReason.Intercepted;

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            AmmoEventBus.ReportProjectileTermination(ctx);
        }        
    }
}
