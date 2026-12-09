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
        private UIManager ui;

        private void Start()
        {
            App.Initialise(ui, masterAsset);

            StartCoroutine(LittleWaiter(1f, App.Menu));

        }

        private IEnumerator LittleWaiter(float interval, Action action)
        {
            yield return new WaitForSeconds(interval);
            action.Invoke();
        }
    }
}
