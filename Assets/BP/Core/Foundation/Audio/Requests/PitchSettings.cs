using System.Collections;
using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    [System.Serializable]
    public struct PitchSettings
    {
        [Range(-3f, 3f)] public float Pitch;
        public bool RandomisePitch;
        [Range(0f, 1f)] public float PitchVariance;

    }
}