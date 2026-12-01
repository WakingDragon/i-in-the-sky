using UnityEngine;

namespace BP.Core.Foundation.Pooling
{
    /// <summary>
    /// Abstraction allows us to use standard vs pooled objects
    /// </summary>
    public interface IObjectProvider<T> where T : UnityEngine.Component
    {
        T Acquire(
            ObjectData data,
            Vector3 pos,
            Quaternion rot
            );

        void Release(T instance);
    }
}
