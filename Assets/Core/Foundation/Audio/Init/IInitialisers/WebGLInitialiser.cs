using System.Xml.Schema;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;

namespace BP.Core.Foundation.Audio.WebGL
{
    /// <summary>
    /// Sets up pool on source gameobject
    /// returns reference of it to the boss
    /// </summary>
    public class WebGLInitialiser : AudioSystemInitialiser
    {
        public override IAudioLibrarian GetLibrarian()
        {
            var lib = new WebGLAudioLibrarian();
            lib.Initialise(assets.Library);
            return lib;
        }

        public override IMixer GetMixer()
        {
            var mixer = new WebGLMixer();
            mixer.Initialise(assets.MasterAsset);
            return mixer;
        }

        public override IAudioPlayer GetPlayer(IAudioPool pool, IMixer mixer)
        {
            var player = new WebGLAudioPlayer();
            player.Initialise(pool, assets.MasterAsset, mixer);
            return player;
        }

        public override IAudioPool GetPool(
            Transform parent,
            int maxInstances)
        {
            var pool = parent.AddComponent<WebGLAudioPool>();
            pool.Initialise(maxInstances);
            return pool;
        }

        
    }
}

