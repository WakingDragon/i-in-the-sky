using BP.Core.Foundation.Audio.WebGL;
using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    public interface IAudioPlayer
    {
        void Initialise(
            IAudioPool pool,
            AudioMasterSettingsAsset masterAsset,
            IMixer mixer);

        IAudioInstance FetchAndPlay(IAudioRequest request);
    }
}
