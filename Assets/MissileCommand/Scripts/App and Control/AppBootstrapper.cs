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
        [SerializeField] private float splashInterval = 1f;

        [Header("Set in Hierarchy")]
        [field: SerializeField]
        private MissileCommandUIController ui;

        private GameControl gc;

        private IEnumerator Start()
        {
            gc = GetComponent<GameControl>();
            if (ui == null) Debug.LogError($"No UI set in AppBootstrapper!");

            yield return null;

            App.Initialise(gc, ui, masterAsset); // allow UI callbacks

            yield return new WaitForSeconds(splashInterval);

            App.Menu();
        }

        private void OnDestroy()
        {
            App.Shutdown();
        }
    }
}
