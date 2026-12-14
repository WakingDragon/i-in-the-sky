using UnityEngine;

namespace BP.Core.Foundation.Audio.UnityAudio
{
    public class UnityAudioInitialiser : AudioSystemInitialiser
    {
        public override IAudioLibrarian GetLibrarian()
        {
            throw new System.NotImplementedException();
        }

        public override IMixer GetMixer()
        {
            throw new System.NotImplementedException();
        }

        public override IAudioPlayer GetPlayer(IAudioPool pool, IMixer mixer)
        {
            throw new System.NotImplementedException();
        }

        public override IAudioPool GetPool(Transform parent, int maxInstances)
        {
            throw new System.NotImplementedException();
        }
    }
}

