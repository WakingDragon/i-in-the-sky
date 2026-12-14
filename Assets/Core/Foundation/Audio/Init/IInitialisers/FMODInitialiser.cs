using UnityEngine;

namespace BP.Core.Foundation.Audio.FMOD
{
    public class FMODInitialiser : AudioSystemInitialiser
    {
        public override IAudioLibrarian GetLibrarian()
        {
            throw new System.NotImplementedException();
        }

        public override IAudioPlayer GetPlayer(IAudioPool pool)
        {
            throw new System.NotImplementedException();
        }

        public override IAudioPool GetPool(Transform parent, int maxInstances)
        {
            throw new System.NotImplementedException();
        }
    }
}

