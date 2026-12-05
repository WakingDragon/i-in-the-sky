using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// This just holds the ObjectData SO used to create the unique library for pooling. it is created dynamically when 'getting' the object
    /// </summary>
    public class RepoolKey : MonoBehaviour
    {
        public GameObject Key { get; private set; }
        public void SetKey(GameObject prefab) => Key = prefab;

    }
}
