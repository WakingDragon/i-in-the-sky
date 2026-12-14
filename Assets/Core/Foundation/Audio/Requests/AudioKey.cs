using UnityEngine;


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
        [field:SerializeField]
        public ClipParams Parameters { get; private set; }

        public void Play()
        {
            AudioBoss.RequestPlay(this);
        }

        public void Play(Vector3 pos)
        {
            AudioBoss.RequestPlay(this, pos);
        }

        public void Play(Transform target)
        {
            AudioBoss.RequestPlay(this, target);
        }
    }
}
