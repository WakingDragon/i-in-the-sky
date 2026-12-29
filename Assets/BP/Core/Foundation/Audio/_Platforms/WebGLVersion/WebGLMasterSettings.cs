using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace BP.Core.Foundation.Audio.WebGL
{
    /// <summary>
    /// Initialises components
    /// </summary>
    [CreateAssetMenu(fileName ="AudioSettings-WebGL",menuName ="BP/Audio/WebGL/Audio Master Settings Asset (WebGL)")]
    public class WebGLMasterSettings : AudioMasterSettingsAsset
    {
        [field: Header("Unity Audio / WebGL Mixer Settings")]
        [field: SerializeField]
        public float DefaultSoundtrackLevel { get; private set; } = 1f; //01 levels

        [field:SerializeField]
        public AudioMixer Mixer { get; private set; }

        [field: SerializeField]
        public Dictionary<TargetChannel, WebGLMixerChannelSetup> ChannelSettings { get; private set; } = new();

    }
}
