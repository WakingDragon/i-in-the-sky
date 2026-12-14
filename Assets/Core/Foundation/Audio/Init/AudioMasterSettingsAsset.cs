using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// Initialises components
    /// </summary>
    public abstract class AudioMasterSettingsAsset : ScriptableObject
    {
        [field:SerializeField]
        public AudioPlatform Platform { get; protected set; }

        [field: SerializeField]
        public int MaxAudioSources { get; protected set; } = 32;
    }
}
