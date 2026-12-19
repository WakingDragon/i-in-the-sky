using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class FlakLauncher
    {
        public static void DeployFlak(
            Vector3 pos, 
            AoeData aoeData)
        {
            var aoe = Pooler.Acquire<AreaEffect>(aoeData.Prefab, pos, Quaternion.identity, ClearupPool.T);
            aoe.SetData(aoeData);
            aoe.Prepare();
            aoe.Deploy();
        }
    }
}
