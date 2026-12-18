using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public class SceneryController
    {
        private GameObject envInstance;

        public void CreateScenery(GameObject prefab)
        {
            RemoveEnvironmentInstance();

            envInstance = Pooler.Acquire(prefab, Vector3.zero, Quaternion.identity, null);
            envInstance.name = "Scenery";
            envInstance.SetActive(true);
        }

        public void ClearScenery()
        {
            RemoveEnvironmentInstance();
        }

        private void RemoveEnvironmentInstance()
        {
            if(envInstance != null) Pooler.Release(envInstance);
            envInstance = null;
        }
    }
}

