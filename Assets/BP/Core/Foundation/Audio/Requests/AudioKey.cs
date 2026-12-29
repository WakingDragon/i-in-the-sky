using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;


namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// This only acts as a key for clips in the actual library
    /// Should contain the clip settings so the library only matches with the clip/fmod source
    /// </summary>
    [CreateAssetMenu(
    fileName = "new_audioKey",
    menuName = "BP/Audio/Audio Request Key")]
    public class AudioKey : ScriptableObject
    {
        [field: SerializeField]
        public ClipParams Parameters { get; private set; } = new ClipParams()
        {
            Loop = false,
            MixerChannel = TargetChannel.SFX1,
            Volume = 1f,
            Pitch = new PitchSettings() 
                { Pitch = 1f, RandomisePitch = false, PitchVariance = 0f },
            SpatialBlend = 0f,
            AutoRepool = true,
            ClipLength = 0.1f,
        };

        public void SetClipLength(float length)
        {
            var p = Parameters;
            p.ClipLength = length;
            Parameters = p;
        }

        public IAudioInstance Play()
        {
            return AudioBoss.RequestPlay(this);
        }

        public IAudioInstance Play(Vector3 pos)
        {
            return AudioBoss.RequestPlay(this, pos);
        }

        public IAudioInstance Play(Transform target)
        {
            return AudioBoss.RequestPlay(this, target);
        }
    }
}
