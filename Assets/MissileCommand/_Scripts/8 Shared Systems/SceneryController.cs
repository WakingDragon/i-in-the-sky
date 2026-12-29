using BP.Core.Foundation.Pooling;
using UnityEngine;

namespace BP.MissileCommand
{
    public class SceneryController
    {
        private GameObject worldInstance;

        public void CreateScenery(GameObject prefab)
        {
            RemoveEnvironmentInstance();

            worldInstance = Pooler.Acquire(prefab, Vector3.zero, Quaternion.identity, null);
            worldInstance.name = "Scenery";
            worldInstance.SetActive(true);
        }

        public void ClearScenery()
        {
            RemoveEnvironmentInstance();
        }

        private void RemoveEnvironmentInstance()
        {
            if(worldInstance != null) Pooler.Release(worldInstance);
            worldInstance = null;
        }
    }
}

