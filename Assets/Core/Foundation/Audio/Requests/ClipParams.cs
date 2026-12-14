using System.Collections;
using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    [System.Serializable]
    public struct ClipParams
    {
        public bool Loop;
        [Range(0f, 1f)] public float SpatialBlend;
    }
}