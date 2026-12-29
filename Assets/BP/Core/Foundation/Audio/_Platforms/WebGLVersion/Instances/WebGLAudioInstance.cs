using UnityEngine;

namespace BP.Core.Foundation.Audio.WebGL
{
    public class WebGLAudioInstance : MonoBehaviour, IAudioInstance
    {
        public AudioInstanceState State { get; private set; }
        public Transform Transform => transform;
        private AudioSource src;
        private bool repoolWhenDone = true;

        #region lifecycle
        private void Awake()
        {
            src = GetComponent<AudioSource>();
        }

        public void Initialise(IAudioRequest request)
        {
            if (src == null) src = GetComponent<AudioSource>();

            var clipParams = request.Parameters;
            var spatialCtx = request.SpatialCtx;

            //set pos or tracking
            if (spatialCtx.Mode == SpatialMode.Target && spatialCtx.Target != null)
            {
                transform.SetParent(spatialCtx.Target, false);
                transform.localPosition = Vector3.zero;
            }
            else if (spatialCtx.Mode == SpatialMode.Position)
            {
                transform.position = spatialCtx.Position;
            }

            //get local resource
            var webgl = (WebGLAudioRequest)request;

            //config src
            UnityAudioSourceConfig.ConfigureUnityAudioSource(
                src,
                webgl.Resource,
                webgl.MixerChannel,
                spatialCtx.Mode,
                clipParams
                );

            //check repool
            if (clipParams.AutoRepool && !clipParams.Loop)
            {
                SetupRepool(clipParams.ClipLength, clipParams.Pitch.Pitch);
            }
        }

        private void Update()
        {
            if (State != AudioInstanceState.Live) return;

            if(repoolWhenDone)
            {
                if (!src.isPlaying) Repack();
            }
        }
        #endregion

        #region commands
        public void Play()
        {
            State = AudioInstanceState.Live;
            gameObject.SetActive(true);
            src.Play();
        }

        public void Continue()
        {
            src.Play();
        }

        public void Stop()
        {
            src.Stop();
        }

        public void Repack()
        {
            //do whatever is locally required
            State = AudioInstanceState.Packed;
            src.Stop();
            AudioBoss.Pool.Return(this);
        }
        #endregion

        #region extra components
        private void SetupRepool(float clipLength, float pitch)
        {
            if(clipLength <= 0f || pitch == 0f)
            {
                repoolWhenDone = false;
                return;
            }
            repoolWhenDone = true;
        }
        #endregion
    }
}
