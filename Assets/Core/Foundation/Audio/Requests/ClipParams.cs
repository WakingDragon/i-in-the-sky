using System.Collections;
using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    [System.Serializable]
    public struct ClipParams
    {
        public bool Loop;
        public TargetChannel MixerChannel;
        [Range(0f, 1f)] public float Volume;
        //[Range(-3f, 3f)] public float Pitch;
        public PitchSettings Pitch;
        [Range(0f, 1f)] public float SpatialBlend;
        public bool AutoRepool;
        public float ClipLength;
        
    }
}