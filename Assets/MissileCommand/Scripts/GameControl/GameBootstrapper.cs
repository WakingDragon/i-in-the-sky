using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using System.Collections;
using UnityEngine;
using System;

namespace BP.MissileCommand
{
    /// <summary>
    /// Starts the main game system by running the static GM
    /// Passes in necessary UIManager reference (attached)
    /// </summary>
    public class GameBootstrapper : MonoBehaviour
    {
        [Header("Set in Hierarchy")]
        [field: SerializeField]
        private UIManager ui;

        private void Start()
        {
            GM.Initialise(this, ui);

            StartCoroutine(LittleWaiter(2f, GM.Menu));

        }

        private IEnumerator LittleWaiter(float interval, Action action)
        {
            yield return new WaitForSeconds(interval);
            action.Invoke();
        }
    }
}
