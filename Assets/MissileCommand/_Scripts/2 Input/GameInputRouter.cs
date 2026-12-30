using System;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Static system that provides glue for various components e.g. player controls, bases, etc.
    /// Also provides dependency injection as a further glue
    /// </summary>
    public class GameInputRouter
    {
        public event Action<Vector3> FireCommand;

        public event Action EndWaveContinueBtnClicked;
        public event Action<UpgradeData> UpgradeSelected;

        private bool canFire = true;

        //firing off is automatic but must be manually turned back on after continue or start new game
        public void EnableFiring() => canFire = true;
        public void DisableFiring() => canFire = false;

        public void RequestFireCommand(Vector3 target)
        {
            if(canFire) FireCommand?.Invoke(target);
        }

        public void GoToUpgradesBtnClicked()
        {
            EndWaveContinueBtnClicked?.Invoke();
        }

        public void UpgradeOptionSelected(UpgradeData choice)
        {
            MSDebug.LogConsole($"Selected upgrade:{choice.Name}");
            //UpgradeSelected?.Invoke(choice);
        }
    }
}
