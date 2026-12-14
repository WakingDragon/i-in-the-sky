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

        #region lifecycle
        public static void Initialise(
            Transform poolParent, 
            AudioInitAssets assets)
        {
            var platform = assets.MasterAsset.Platform;

            InitialiserFactory.ConstructInitialiser(platform, assets, out AudioSystemInitialiser init);

            librarian = init.GetLibrarian();
            Pool = init.GetPool(poolParent, assets.MasterAsset.MaxAudioSources);
            player = init.GetPlayer(Pool);

            OnAudioInitialised?.Invoke();
        }

        public static void Shutdown()
        {
            librarian = null;
            Debug.LogWarning("need to shutdown: pool, player");
        }
        #endregion

        #region route incoming requests
        public static void RequestPlay(AudioKey key) //plays at listener
        {
            var ctx = GetSpatialContext();
            ProcessRequest(key, ctx);
        }

        public static void RequestPlay(AudioKey key, Vector3 loc) //plays at location
        {
            var ctx = GetSpatialContext(loc);
            ProcessRequest(key, ctx);
        }

        public static void RequestPlay(AudioKey key, Transform target) //audioinstance is childed to a gameobject
        {
            var ctx = GetSpatialContext(target);
            ProcessRequest(key, ctx);            
        }
        #endregion

        #region process requests
        private static void ProcessRequest(AudioKey key, SpatialContext ctx)
        {
            var request = librarian.GenerateRequest(key);
            request.SpatialCtx = ctx;

            player.Play(request);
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
    }
}

