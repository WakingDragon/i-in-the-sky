using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Triggered by the player projectile on target reached
    /// </summary>
    public class FlakDeployer : MonoBehaviour, IDetonator
    {
        [SerializeField]
        private AoeData flakData;

        public void Detonate(Dmg dmg, Vector3 pos, ITarget target = null)
        {            
            if (flakData == null)
            {
                Debug.Log($"No {nameof(flakData)} supplied on {nameof(FlakDeployer)}");
                return;
            }

            //flak is triggered here
            FlakLauncher.DeployFlak(pos, flakData);
        }
    }
}
