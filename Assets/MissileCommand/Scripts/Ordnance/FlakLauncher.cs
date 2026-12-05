using BP.Core.Foundation.Pooling;
using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand
{
    public static class FlakLauncher
    {
        public static void DeployFlak(
            Vector3 pos, 
            AoeData aoeData)
        {
            var aoe = Pooler.Acquire<AoeImpact>(aoeData.Prefab, pos, Quaternion.identity, null);
            aoe.SetData(aoeData);
            aoe.Prepare();
            aoe.Deploy();
        }
    }
}
