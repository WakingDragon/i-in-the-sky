using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    public abstract class AudioSystemInitialiser
    {
        protected AudioInitAssets assets;

        public virtual void Setup(AudioInitAssets assets)
        {
            this.assets = assets;
        }

        public abstract IAudioLibrarian GetLibrarian();
        public abstract IMixer GetMixer();
        public abstract IAudioPool GetPool(Transform parent, int maxInstances);
        public abstract IAudioPlayer GetPlayer(IAudioPool pool, IMixer mixer);
    }
}

