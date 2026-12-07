using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class GM
    {
        private static UIManager UI;
        private static PauseController pauseControl;

        public static GameState GameState { get; private set; } = GameState.Initialising;
        public static bool GameInProgress { get; private set; } = false;
        public static bool IsPaused => pauseControl.IsPaused;

        public static void Initialise(
            GameBootstrapper booter, 
            UIManager ui)
        {
            //set refs
            UI = ui;
            GameState = GameState.Initialising;

            //init core modules
            MouseInput.Initialise();
            MouseInput.SetInputMode(MouseInputMode.UI);

            pauseControl = new PauseController();
            
            UI.Initialize();
            UI.UpdateGameState(UICtxSnapshot());

            Pooler.InitialisePool();
            
            //Register listeners
            MissileCommandPlayer.PauseClicked += PauseClicked;

            //set states
            pauseControl.Unpause();
        }

        public static void Menu()
        {
            GameState = GameState.Menu;

            pauseControl.Pause();
            UI.UpdateGameState(UICtxSnapshot());
        }

        private static void PauseClicked()
        {
            Debug.Log("pause clicked");

            if (GameState == GameState.Gameplay)
                UI.UpdateGameState(UICtxSnapshot());
        }

        private static UIStateContext UICtxSnapshot()
        {
            return new UIStateContext()
            {
                State = GameState,
                HasLiveGame = GameInProgress
            };
        }
    }
}
