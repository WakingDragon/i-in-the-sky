using BP.Core.Foundation.Pooling;
using System.Collections.Generic;
using UnityEngine;

namespace BP.Core.Foundation.Audio.WebGL
{
    /// <summary>
    /// Takes in the audio go in hierarchy
    /// sets up the 
    /// </summary>
    public class WebGLAudioPool : MonoBehaviour, IAudioPool
    {
        private Transform t;
        private int maxInstances = 32;
        private IAudioInstance prefab; //generated programmatically
        private List<IAudioInstance> active, available;

        #region lifecycle
        public void Initialise(int maxInstances)
        {
            active = new();
            available = new();
            this.maxInstances = maxInstances;
            t = transform; //cached for speed
            PrepopulateInstances();
        }

        private void PrepopulateInstances()
        {
            for (int i = 0; i < maxInstances; i++)
            {
                available.Add(CreateInstance());
            }
        }

        private IAudioInstance CreateInstance()
        {
            GameObject go = new GameObject("AudioInstance");
            go.transform.SetParent(t, false);
            var a = go.AddComponent<AudioSource>();
            a.playOnAwake = false;
            IAudioInstance instance = go.AddComponent<WebGLAudioInstance>();
            go.SetActive(false);
            return instance;
        }
        #endregion

        #region acquire
        public IAudioInstance GetInstance(IAudioRequest request)
        {
            IAudioInstance instance = null;
            if (available.Count > 0)
            {
                instance = available[0];
                active.Add(instance);
                available.Remove(instance);
            }
            else
            {
                Debug.LogWarning($"Run out of instances. Need to prioritise!");
            }
            return instance;
        }
        #endregion

        #region release
        public void Return(IAudioInstance instance)
        {
            //shutdown
            if (instance.State != AudioInstanceState.Packed) instance.Repack();
            var it = instance.Transform;
            it.SetParent(t);
            it.localPosition = Vector3.zero;
            it.gameObject.SetActive(false);

            //update pool
            if(active.Contains(instance)) active.Remove(instance);
            if(!available.Contains(instance)) available.Add(instance);
            if (!available.Contains(instance)) Debug.LogWarning("Rogue audio instance in world");
        }
        #endregion
    }
}
