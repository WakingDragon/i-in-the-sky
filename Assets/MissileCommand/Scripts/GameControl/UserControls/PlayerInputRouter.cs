using System;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Static system that provides glue for various components e.g. player controls, bases, etc.
    /// Also provides dependency injection as a further glue
    /// </summary>
    public static class PlayerInputRouter
    {
        public static InputControlState State { get; private set; }

        public static event Action<Vector3> FireCommand;
        public static event Action PauseClicked;
        public static event Action NewGameClicked;
        public static event Action SettingsClicked;
        public static event Action SettingsDoneClicked;
        //public static event Action ContinueGameClicked;

        public static void RequestFireCommand(Vector3 target)
        {
            FireCommand?.Invoke(target);
        }

        #region menu
        public static void RequestNewGame()
        {
            NewGameClicked?.Invoke();
        }

        public static void RequestContinue()
        {
            Debug.Log("continue game clicked");
        }

        public static void RequestSettings()
        {
            SettingsClicked?.Invoke();
        }

        public static void RequestSettingsDone()
        {
            SettingsDoneClicked?.Invoke();
        }
        #endregion

        public static void RequestPause()
        {
            PauseClicked?.Invoke();
        }
    }
}
