using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// This interface defines the contract for any object pooling implementation.
    /// TBD!
    /// </summary>
    public interface IPool
    {
        T Acquire<T>(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent) where T : Component;

        GameObject Acquire(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent);

        void Release(GameObject instance);
    }
}
