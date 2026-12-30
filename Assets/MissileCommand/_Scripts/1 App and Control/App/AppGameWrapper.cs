using System;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// GameControl always derives from this in this template model
    /// Enables App to handover and run setup stuff in GC whilst retaining separation
    /// </summary>
    public abstract class AppGameWrapper : MonoBehaviour
    {
        #region lifecycle
        public abstract void Initialise();
        public abstract void Shutdown();
        #endregion

        #region menu
        public abstract void StartNewGame(Action onReadyToCloseMenu);
        public abstract void ContinueGame();
        public abstract void PauseGame();
        #endregion
    }
}
