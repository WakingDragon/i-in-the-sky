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
        public static event Action ContinueGameClicked;
        public static event Action EndWaveContinueBtnClicked;
        public static event Action<UpgradeData> UpgradeSelected;

        private static bool canFire = true;

        //firing off is automatic but must be manually turned back on after continue or start new game
        public static void EnableFiring() => canFire = true;
        public static void DisableFiring() => canFire = false;

        public static void RequestFireCommand(Vector3 target)
        {
            if(canFire) FireCommand?.Invoke(target);
        }

        #region menu
        public static void RequestNewGame()
        {
            NewGameClicked?.Invoke();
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

        public static void RequestContinue()
        {
            ContinueGameClicked?.Invoke();
        }

        public static void GoToUpgradesBtnClicked()
        {
            EndWaveContinueBtnClicked?.Invoke();
        }

        public static void UpgradeOptionSelected(UpgradeData choice)
        {
            MSDebug.LogConsole($"Selected upgrade:{choice.Name}");
            //UpgradeSelected?.Invoke(choice);
        }
    }
}
