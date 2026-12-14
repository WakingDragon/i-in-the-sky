using UnityEngine;
using UnityEngine.Audio;

namespace BP.Core.Foundation.Audio.WebGL
{
    public struct WebGLAudioRequest : IAudioRequest
    {
        public ClipParams Parameters { get; set; }
        public SpatialContext SpatialCtx { get; set; }
        public AudioClip Resource;
        public AudioMixerGroup MixerChannel;
    }
}

