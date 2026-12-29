using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Triggered by the player projectile on target reached
    /// </summary>
    public class FlakDeployer : MonoBehaviour, ITerminationEffect
    {
        [SerializeField]
        private AoeData flakData;

        [field:SerializeField] public TerminationReason TriggerReason { get; private set; } = TerminationReason.TargetReached;

        public void ApplyTerminationEffect(TerminationContext ctx)
        {
            if (flakData == null)
            {
                Debug.Log($"No {nameof(flakData)} supplied on {nameof(FlakDeployer)}");
                return;
            }

            //flak is triggered here
            FlakLauncher.DeployFlak(ctx.ProjectilePosition, flakData);
        }
    }
}
