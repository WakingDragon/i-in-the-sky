using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    public enum AudioInstanceState
    {
        Packed,
        Live
    }

    public interface IAudioInstance
    {
        AudioInstanceState State { get; }
        Transform Transform { get; }
        void Initialise(IAudioRequest request);
        void Play();
        void Continue();
        void Stop();
        void Repack();
    }
}
