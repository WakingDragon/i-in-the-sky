using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    public interface IAudioPool
    {
        void Initialise(int maxInstances);
        IAudioInstance GetInstance(IAudioRequest request);
        void Return(IAudioInstance instance);
    }
}
