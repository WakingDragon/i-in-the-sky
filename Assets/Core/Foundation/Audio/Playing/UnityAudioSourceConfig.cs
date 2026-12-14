using UnityEngine;
using UnityEngine.Audio;

namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// Works for both webgl and unityaudio projects
    /// </summary>
    public static class UnityAudioSourceConfig
    {
        public static void ConfigureUnityAudioSource(
            AudioSource src,
            AudioClip resource,
            AudioMixerGroup mixerGroup,
            SpatialMode spatialMode,
            ClipParams settings
            )
        {
            src.generator = resource;
            src.outputAudioMixerGroup = mixerGroup;
            src.playOnAwake = false;
            src.loop = settings.Loop;
            src.pitch = settings.Pitch.Pitch;
            SetSpatialBlendByMode(src, spatialMode, settings.SpatialBlend);
        }

        private static void SetSpatialBlendByMode(
            AudioSource src,
            SpatialMode spatialMode,
            float blend
            )
        {
            if (spatialMode == SpatialMode.NonSpatial)
            {
                src.spatialBlend = 0f;
            }
            else
            {
                src.spatialBlend = blend;
            }
        }
    }
}
