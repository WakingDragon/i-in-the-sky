using BP.Core.InputSystem.MouseOnly;
using System;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Static system that provides glue for various components e.g. player controls, bases, etc.
    /// Also provides dependency injection as a further glue
    /// </summary>
    public class AppInputRouter
    {
        public MouseInputMode Mode { get; private set; }
        public event Action PauseClicked;
        public event Action NewGameClicked;
        public event Action SettingsClicked;
        public event Action SettingsDoneClicked;
        public event Action ContinueGameClicked;

        #region control input mode
        public void Initialise(MouseInputMode startingMode)
        {
            MouseInput.Initialise();
            Mode = startingMode;
            MouseInput.SetInputMode(Mode);
        }

        public void SetInputMode(MouseInputMode mode)
        {
            Mode = mode;
            MouseInput.SetInputMode(Mode);
        }

        public void SetUIMode() => SetInputMode(MouseInputMode.UI);
        public void SetGameplayMode() => SetInputMode(MouseInputMode.Gameplay);
        #endregion

        //inputs
        public void MenuNewGameClicked()
        {
            NewGameClicked?.Invoke();
        }

        public void SettingsBtnClicked()
        {
            SettingsClicked?.Invoke();
        }

        public void MenuSettingsDoneClicked()
        {
            SettingsDoneClicked?.Invoke();
        }

        public void PauseButtonClicked()
        {
            PauseClicked?.Invoke();
        }

        public void MenuContinueGameClicked()
        {
            ContinueGameClicked?.Invoke();
        }
    }
}
