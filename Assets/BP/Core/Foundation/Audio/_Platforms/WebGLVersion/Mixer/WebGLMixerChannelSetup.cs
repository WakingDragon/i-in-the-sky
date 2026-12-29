using UnityEngine;
using UnityEngine.Audio;

namespace BP.Core.Foundation.Audio.WebGL
{
    [System.Serializable]
    public struct WebGLMixerChannelSetup
    {
        public AudioMixerGroup Group;
        public string VolumeParam;
    }
}
