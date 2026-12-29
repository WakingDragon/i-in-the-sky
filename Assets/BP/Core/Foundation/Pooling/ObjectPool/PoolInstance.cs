using System.Collections.Generic;
using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// Individual pool. manages own items and inventory within the PoolInHierarchy
    /// </summary>
    public class PoolInstance
    {
        private Transform poolInHierarchy;
        private Stack<GameObject> contents;
        private GameObject key;

        public PoolInstance(GameObject key, Transform poolTransform)
        {
            poolInHierarchy = poolTransform;
            this.key = key;
            contents = new();
        }

        public GameObject FetchFromPool(out GameObject instance)
        {
            if(contents.Count > 0)
            {
                instance = contents.Pop();
            }
            else
            {
                instance = Pooler.InstantiateInstance(key, Vector3.zero, Quaternion.identity, poolInHierarchy);
            }
            return instance;
        }

        public void ReturnToPool(GameObject instance)
        {
            instance.SetActive(false);
            contents.Push(instance);
            Pooler.SetPosRotT(instance, poolInHierarchy);
        }
    }
}
