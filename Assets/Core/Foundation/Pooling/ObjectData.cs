using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// The parent to all poolable objects
    /// </summary>
    public class ObjectData : ScriptableObject
    {
        [field:SerializeField]
        public GameObject prefab { get; private set; }
    }
}
