using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public class DropFlakOnInterception : MonoBehaviour, ITerminationEffect
    {
        [SerializeField]
        private AoeData flakData;

        public TerminationReason TriggerReason => TerminationReason.Intercepted;

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            FlakLauncher.DeployFlak(transform.position, flakData);
        }
    }
}
