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
        [Header("Set in Hierarchy")]
        [SerializeField] private AppGameWrapper game;

        private IEnumerator Start()
        {
            var appUI = GetComponent<AppUI>();

            yield return null; //allow UI to reg callbacks

            App.Initialise(appUI, game);

            yield return null;

            App.Activate();
        }

        private void OnDestroy()
        {
            App.Shutdown();
        }
    }
}
