using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// Sets up an object pool in the hierarchy and returns the IPool to the Pooler
    /// </summary>
    public class PoolInitialiser
    {
        private Vector3 poolWorldPos = new Vector3(0f, 0f, 0f);
        private string poolName = "ObjectPool";

        public IPool InitialisePool()
        {
            var poolGO = new GameObject(poolName);
            poolGO.transform.position = poolWorldPos;
            poolGO.name = poolName;
            var pool = poolGO.AddComponent<PoolInHierarchy>();
            return pool;
        }
    }
}
