using BP.Core.Foundation.Audio.WebGL;
using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// Gets an IAudioClip from the relevant library type and returns to the boss
    /// </summary>
    public interface IAudioLibrarian
    {
        void Initialise(AudioLibrary library);
        IAudioRequest GenerateRequest(AudioKey key);
    }
}