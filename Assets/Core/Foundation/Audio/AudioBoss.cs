using BP.Core.Foundation.Audio.WebGL;
using System;
using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// Universal static audio controller
    /// Place the Audio prefab in the scene + inject platform-relevant assets
    /// </summary>
    public static class AudioBoss
    {
        //Hook this static up using interfaces so the functionality in each sub-type can be instances depending on the functionality selected.
        //State management        
        public static event Action OnAudioInitialised;

        //Interface-based workers
        private static IAudioLibrarian librarian;
        public static IAudioPool Pool;
        private static IAudioPlayer player;
        private static IMixer mixer;

        #region lifecycle
        public static void Initialise(
            Transform poolParent, 
            AudioInitAssets assets)
        {
            var platform = assets.MasterAsset.Platform;

            InitialiserFactory.ConstructInitialiser(platform, assets, out AudioSystemInitialiser init);

            librarian = init.GetLibrarian();
            Pool = init.GetPool(poolParent, assets.MasterAsset.MaxAudioSources);
            mixer = init.GetMixer();
            player = init.GetPlayer(Pool, mixer);

            OnAudioInitialised?.Invoke();
        }

        public static void Shutdown()
        {
            librarian = null;
            Debug.LogWarning("need to shutdown: pool, player");
        }
        #endregion

        #region route incoming requests
        public static IAudioInstance RequestPlay(AudioKey key) //plays at listener
        {
            var ctx = GetSpatialContext();
            return ProcessRequest(key, ctx);
        }

        public static IAudioInstance RequestPlay(AudioKey key, Vector3 loc) //plays at location
        {
            var ctx = GetSpatialContext(loc);
            return ProcessRequest(key, ctx);
        }

        public static IAudioInstance RequestPlay(AudioKey key, Transform target) //audioinstance is childed to a gameobject
        {
            var ctx = GetSpatialContext(target);
            return ProcessRequest(key, ctx);            
        }
        #endregion

        #region process requests
        private static IAudioInstance ProcessRequest(AudioKey key, SpatialContext ctx)
        {
            var request = librarian.GenerateRequest(key);            
            request.SpatialCtx = ctx;

            return player.FetchAndPlay(request);
        }
        #endregion

        #region spatial context factor (break to new class)
        private static SpatialContext GetSpatialContext()
        {
            var ctx = new SpatialContext();
            ctx.Mode = SpatialMode.NonSpatial;
            return ctx;
        }

        private static SpatialContext GetSpatialContext(Vector3 pos)
        {
            var ctx = new SpatialContext();
            ctx.Mode = SpatialMode.Position;
            ctx.Position = pos;
            return ctx;
        }

        private static SpatialContext GetSpatialContext(Transform target)
        {
            var ctx = new SpatialContext();
            ctx.Mode = SpatialMode.Target;
            ctx.Target = target;
            return ctx;
        }
        #endregion

        #region levels / volume control
        public static float GetVolume(TargetChannel channel)
        {
            return mixer.GetVolume(channel);
        }

        public static void SetVolume(TargetChannel channel, float vol)
        {
            mixer.SetVolume(channel, vol);
        }
        #endregion
    }
}

