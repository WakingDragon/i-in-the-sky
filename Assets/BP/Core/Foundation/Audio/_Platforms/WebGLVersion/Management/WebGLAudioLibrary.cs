using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


namespace BP.Core.Foundation.Audio.WebGL
{
    /// <summary>
    /// This only acts as a key for clips in the actual library
    /// Triggers warning if key is not in library
    /// </summary>
    [CreateAssetMenu(
    fileName = "AudioLibraryWebGL",
    menuName = "BP/Audio/WebGL/Audio Library Asset")]
    public class WebGLAudioLibrary : AudioLibrary
    {
        [SerializeField]
        private Dictionary<AudioKey, AudioClip[]> clips = new();

        public Dictionary<AudioKey, AudioClip[]> GetLibrary()
        {
            return clips;
        }
    }
}
