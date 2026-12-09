using UnityEngine;
using System.Collections.Generic;

namespace BP.Core.Foundation.Pooling
{
    public class PoolInHierarchy : MonoBehaviour, IPool
    {
        private Transform t;
        private Dictionary<GameObject, PoolInstance> master = new Dictionary<GameObject, PoolInstance>();

        private void Awake()
        {
            t = transform;
            gameObject.SetActive(false);
        }

        #region ipool implementation
        public T Acquire<T>(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent) where T : Component
        {
            GetOrCreatePool(prefab, out var pool);
            pool.FetchFromPool(out GameObject instance);
            Pooler.SetPosRotT(instance, pos, rot, parent);
            return instance.GetComponent<T>();
        }

        public GameObject Acquire(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            GetOrCreatePool(prefab, out var pool);
            pool.FetchFromPool(out GameObject instance);
            Pooler.SetPosRotT(instance, pos, rot, parent);
            return instance;
        }

        public void Release(GameObject instance)
        {
            if(InstanceHasValidKey(instance, out GameObject key))
            {
                master[key].ReturnToPool(instance);
            }
            else
            {
                Pooler.DestroyInstance(instance);
            }

        }
        #endregion

        #region pool instance controls
        private PoolInstance GetOrCreatePool(
            GameObject prefab, 
            out PoolInstance pool)
        {
            if (!master.ContainsKey(prefab))
            {
                pool = new PoolInstance(prefab, t);
                master.Add(prefab, pool);
            }
            else
            {
                pool = master[prefab];
            }
            return pool;
        }

        private bool InstanceHasValidKey(GameObject instance, out GameObject key)
        {
            key = null;
            var repoolKey = instance.GetComponent<RepoolKey>();
            if (repoolKey == null) return false;
            key = repoolKey.Key;

            if (key != null && master.ContainsKey(key)) return true;
            return false;
        }
        #endregion
    }
}
