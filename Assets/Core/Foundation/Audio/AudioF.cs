using UnityEngine;
using UnityEngine.Rendering;

namespace BP.Core.Foundation.Audio
{
    public static class AudioF
    {
        #region convert 01 to decibels
        public static float ConvertDbTo01(float volDecibels)
        {
            return Mathf.Clamp(Mathf.Pow(10f, volDecibels / 20f),0f,1f);
        }

        public static float Convert01ToDb(float vol01)
        {
            return 20f * Mathf.Log10(Mathf.Max(Mathf.Clamp01(vol01), 0.0001f));
        }
        #endregion

        #region pitch and clip time
        public static ClipParams TryRandomisePitch(
            ClipParams clipParams,
            float originalLength
            )
        {
            var ps = clipParams.Pitch;

            if(ps.RandomisePitch)
            {
                ps.Pitch = RandomisePitch(ps.Pitch, ps.PitchVariance);
                ps.RandomisePitch = false;
            }

            //recompile and return
            clipParams.Pitch = ps;
            clipParams.ClipLength = CalculateLengthFromPitch(originalLength, ps.Pitch);

            return clipParams;
        }

        public static float RandomisePitch(
            float pitch,
            float variance
            )
        {
            if (variance == 0f) return pitch;

            return Random.Range(pitch - variance, pitch + variance);
        }

        public static float CalculateLengthFromPitch(float originalLength, float pitch)
        {
            if (pitch == 0f) pitch = 1f;
            return originalLength / Mathf.Abs(pitch);
        }
        #endregion
    }
}
