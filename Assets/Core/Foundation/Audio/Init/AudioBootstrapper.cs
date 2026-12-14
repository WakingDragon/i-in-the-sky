using System;
using System.Collections;
using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// Put in the hierarchy. Optionally can link to and call from some initialiser
    /// Use this to plug in the relevant modules and supply them to AudioBoss
    /// </summary>
    public class AudioBootstrapper : MonoBehaviour
    {
        [SerializeField] private bool initOnAwake = true;

        [Header("Assets")]
        [SerializeField] private AudioInitAssets Assets;

        [Header("Debugs")]
        [SerializeField] private AudioKey soundtrack;

        #region lifecycle
        private void Awake()
        {
            if (initOnAwake) Initialise();
        }

        public void Initialise()
        {
            AudioBoss.Initialise(transform, Assets);
            StartCoroutine(PauseAFrameForDebug());
        }

        private IEnumerator PauseAFrameForDebug()
        {
            yield return null;
            soundtrack.Play();
        }
        #endregion
    }
}
