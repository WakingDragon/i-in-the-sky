using Unity.VisualScripting;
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

        public override IAudioPlayer GetPlayer(IAudioPool pool)
        {
            var player = new WebGLAudioPlayer();
            player.Initialise(pool);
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

