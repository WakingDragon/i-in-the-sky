using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// This is a generic, static method for getting/releasing GOs
    /// It returns the component type requested
    /// If a pool is not registered (optional module), it uses default Instantiate/Destroy methods on GOs
    /// </summary>
    public static class GameObjectFactory
    {
        private static IPool pool;

        public static void RegisterPool(IPool pool)
        {
            GameObjectFactory.pool = pool;
        }

        public static T Acquire<T>(ObjectData data, Vector3 pos, Quaternion rot) where T : Component
        {
            T t = null;
            if (pool == null)
            {
                var go = GameObject.Instantiate(data.prefab, pos, rot);
                t = go.GetComponent<T>();
            }
            else
            {
                t = pool.Acquire<T>(data, pos, rot);
            }
            AttachRepoolKey(t.gameObject, data);
            return t;
        }

        private static void AttachRepoolKey(GameObject go, ObjectData data)
        {
            if(!go.TryGetComponent<RepoolKey>(out var repoolKey))
            {
                repoolKey = go.AddComponent<RepoolKey>();
            }
            repoolKey.SetKey(data);
        }

        public static void Release(GameObject instance)
        {
            if (pool == null)
            {
                GameObject.Destroy(instance);
            }
            else
            {
                pool.Release(instance);
            }
            
        }
    }
}
