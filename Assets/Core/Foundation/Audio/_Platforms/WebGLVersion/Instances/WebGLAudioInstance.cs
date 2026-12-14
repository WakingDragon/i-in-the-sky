using BP.Core.Foundation.Pooling;
using System.Collections.Generic;
using UnityEngine;

namespace BP.Core.Foundation.Audio.WebGL
{
    public class WebGLAudioInstance : MonoBehaviour, IAudioInstance
    {
        public AudioInstanceState State { get; private set; }
        public Transform Transform => transform;
        private AudioSource src;

        private void Awake()
        {
            src = GetComponent<AudioSource>();
        }

        public void Initialise(IAudioRequest request)
        {
            //get local resource
            var webgl = (WebGLAudioRequest)request;
            var resource = webgl.Resource;

            //config src
            if (src == null) src = GetComponent<AudioSource>();
            UnityAudioSourceConfig.ConfigureUnityAudioSource(
                src,
                resource,
                request.SpatialCtx.Mode,
                request.Parameters
                );
        }

        public void Play()
        {
            State = AudioInstanceState.Live;
            gameObject.SetActive(true);
            src.Play();
        }

        public void Repack()
        {
            //do whatever is locally required

            State = AudioInstanceState.Packed;
            AudioBoss.Pool.Return(this);
        }
    }
}
