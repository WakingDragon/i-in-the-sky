using System;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Static system that provides glue for various components e.g. player controls, bases, etc.
    /// Also provides dependency injection as a further glue
    /// </summary>
    public static class MissileCommandPlayer
    {
        public static InputControlState State { get; private set; }

        public static event Action<Vector3> FireCommand;
        public static event Action PauseClicked;

        public static void RequestFireCommand(Vector3 target)
        {
            FireCommand?.Invoke(target);
        }

        #region menu
        public static void RequestNewGame()
        {
            Debug.Log("new game clicked");
        }

        public static void RequestContinue()
        {
            Debug.Log("continue game clicked");
        }
        #endregion

        public static void RequestPause()
        {
            PauseClicked?.Invoke();
        }
    }
}
