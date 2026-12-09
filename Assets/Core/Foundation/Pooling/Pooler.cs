using UnityEditor.PackageManager;
using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// Call Pooler.InitialisePool() from a gamemanager or something
    /// This is a generic, static method for getting/releasing GOs
    /// It returns the component type requested
    /// If a pool is not registered (optional module), it uses default Instantiate/Destroy methods on GOs
    /// </summary>
    public static class Pooler
    {
        private static IPool poolManager;

        #region pool setup
        public static void InitialisePool()
        {
            var init = new PoolInitialiser();
            poolManager = init.InitialisePool();
        }

        public static void RegisterPool(IPool newPoolManager)
        {
            poolManager = newPoolManager;
        }
        #endregion

        #region acquire and release
        public static T Acquire<T>(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent) where T : Component
        {
            T t = null;
            if (poolManager == null)
            {
                var go = InstantiateInstance(prefab, pos, rot, parent);
                t = go.GetComponent<T>();
            }
            else
            {
                t = poolManager.Acquire<T>(prefab, pos, rot, parent);
            }
            AttachRepoolKey(t.gameObject, prefab);
            return t;
        }

        public static GameObject Acquire(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            GameObject go;
            if (poolManager == null)
            {
                go = InstantiateInstance(prefab, pos, rot, parent);
            }
            else
            {
                go = poolManager.Acquire(prefab, pos, rot, parent);
            }
            AttachRepoolKey(go, prefab);
            return go;
        }

        private static void AttachRepoolKey(GameObject go, GameObject prefab)
        {
            if(!go.TryGetComponent<RepoolKey>(out var repoolKey))
            {
                repoolKey = go.AddComponent<RepoolKey>();
            }
            repoolKey.SetKey(prefab);
        }

        public static void Release(GameObject instance)
        {
            if (poolManager == null)
            {
                DestroyInstance(instance);
            }
            else
            {
                poolManager.Release(instance);
            }
            
        }
        #endregion

        #region general pool functions
        public static void SetPosRotT(GameObject instance, Transform parent)
        {
            instance.transform.parent = parent;
            instance.transform.position = Vector3.zero;
            instance.transform.rotation = Quaternion.identity;
        }

        public static void SetPosRotT(GameObject instance, Vector3 pos, Quaternion rot, Transform parent)
        {
            instance.transform.parent = parent;
            instance.transform.position = pos;
            instance.transform.rotation = rot;
        }

        public static GameObject InstantiateInstance(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
        {
            GameObject go;
            if (prefab == null) Debug.LogWarning($"no prefab supplied");
            if(parent == null)
            {
                go = GameObject.Instantiate(prefab, pos, rot);
                return go;
            }
            go = GameObject.Instantiate(prefab, pos, rot, parent);
            return go;
        }

        public static void DestroyInstance(GameObject instance)
        {
            GameObject.Destroy(instance);
        }
        #endregion
    }
}
