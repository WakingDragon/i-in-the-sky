using System.Collections;
using UnityEngine;
using System;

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

        [Header("Set in Hierarchy")]
        [field: SerializeField]
        private MissileCommandUIController ui;

        private void Start()
        {
            var gc = GetComponent<GameControl>();
            if (ui == null) Debug.LogError($"No UI set in AppBootstrapper!");
            App.Initialise(gc, ui, masterAsset);

            StartCoroutine(LittleWaiter(1f, App.Menu));
        }

        private IEnumerator LittleWaiter(float interval, Action action)
        {
            yield return new WaitForSeconds(interval);
            action.Invoke();
        }

        private void OnDestroy()
        {
            App.Shutdown();
        }
    }
}
