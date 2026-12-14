using System.Collections;
using UnityEngine;
using System;
using BP.Core.Foundation.Audio;

namespace BP.MissileCommand
{
    /// <summary>
    /// Starts the main game system by running the static GM
    /// Passes in necessary UIManager reference (attached)
    /// </summary>
    public class AppBootstrapper : MonoBehaviour
    {
        [SerializeField]
        private MasterAsset masterAsset;

        [Header("Debugging")]
        [SerializeField] private AudioKey testAudio;
        [SerializeField] private float splashInterval = 1f;

        [Header("Set in Hierarchy")]
        [field: SerializeField]
        private MissileCommandUIController ui;

        private GameControl gc;

        private void Start()
        {
            gc = GetComponent<GameControl>();
            if (ui == null) Debug.LogError($"No UI set in AppBootstrapper!");
            StartCoroutine(WaitFrameBeforeInit()); // allow UI callbacks
            StartCoroutine(PauseBeforeMenu(splashInterval, App.Menu));
        }

        private IEnumerator WaitFrameBeforeInit()
        {
            yield return null;
            InitialiseApp();
        }

        private void InitialiseApp()
        {
            App.Initialise(gc, ui, masterAsset);
        }

        private IEnumerator PauseBeforeMenu(float interval, Action action)
        {
            //yield return null;
            testAudio.Play();
            yield return new WaitForSeconds(interval);
            action.Invoke();
        }

        private void OnDestroy()
        {
            App.Shutdown();
        }
    }
}
