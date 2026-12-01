using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// This interface defines the contract for any object pooling implementation.
    /// TBD!
    /// </summary>
    public interface IPool
    {
        T Acquire<T>(ObjectData data, Vector3 pos, Quaternion rot) where T : Component;

        void Release(GameObject instance);
    }
}
