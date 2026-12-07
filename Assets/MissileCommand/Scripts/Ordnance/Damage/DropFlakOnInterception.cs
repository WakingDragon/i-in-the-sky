using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public class DropFlakOnInterception : MonoBehaviour, ITerminationEffect
    {
        [SerializeField]
        private AoeData flakData;

        public TerminationReason TriggerReason => TerminationReason.Intercepted;

        public void Apply(TerminationContext ctx)
        {
            FlakLauncher.DeployFlak(transform.position, flakData);
        }
    }
}
