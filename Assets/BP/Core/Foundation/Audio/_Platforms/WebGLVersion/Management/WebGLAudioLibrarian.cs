using UnityEngine;
using System.Collections.Generic;

namespace BP.Core.Foundation.Audio.WebGL
{
    public class WebGLAudioLibrarian : IAudioLibrarian
    {
        private WebGLAudioLibrary library;
        private Dictionary<AudioKey, AudioClip[]> clips;

        public void Initialise(AudioLibrary lib)
        {
            if (lib is not WebGLAudioLibrary)
            {
                Debug.LogError($"wrong library type supplied");
                return;
            }

            library = (WebGLAudioLibrary)lib;
            clips = library.GetLibrary();
        }

        

        public IAudioRequest GenerateRequest(AudioKey key)
        {
            //get audio clip
            var resource = FindResource(key);

            //check randomisations
            var cp = AudioF.TryRandomisePitch(key.Parameters, resource.length);

            //return compiled request
            return CompileRequest(cp, resource);
        }

        private AudioClip FindResource(AudioKey key)
        {
            AudioClip clip;
            if (clips.ContainsKey(key))
            {
                clip = GetSingleClip(clips[key]);
                if(clip == null) Debug.LogError($"Clip missing in library: {key}");
            }
            else
            {
                clip = null;
                Debug.LogError($"Key not found in library: {key}");
            }
            return clip;
        }

        private AudioClip GetSingleClip(AudioClip[] clips)
        {
            if (clips.Length == 0) return null;

            return clips[Random.Range(0,clips.Length)];
        }

        private IAudioRequest CompileRequest(ClipParams p, AudioClip resource)
        {
            var request = new WebGLAudioRequest
            {
                Parameters = p,
                Resource = resource
            };
            return request;
        }
    }
}

