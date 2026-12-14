using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    public interface IAudioPlayer
    {
        void Initialise(IAudioPool pool);

        void Play(IAudioRequest request);
    }
}
