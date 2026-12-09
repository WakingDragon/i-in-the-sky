using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class App
    {
        public static GameControl Game { get; private set; }
        private static UIManager UI;
        private static PauseController pauseControl;
        private static MasterAsset assets;

        public static AppState State { get; private set; } = AppState.Initialising;
        public static bool GameInProgress { get; private set; } = false;
        public static bool IsPaused => pauseControl.IsPaused;

        public static void Initialise(
            UIManager ui,
            MasterAsset masterAsset)
        {
            //set refs
            assets = masterAsset;
            UI = ui;
            State = AppState.Initialising;

            //init core modules
            Game = new GameControl(
                assets
                );
            MouseInput.Initialise();
            MouseInput.SetInputMode(MouseInputMode.UI);

            pauseControl = new PauseController();
            
            UI.Initialize();
            UI.UpdateGameState(UICtxSnapshot());

            Pooler.InitialisePool();
            
            //Register listeners
            PlayerInputRouter.PauseClicked += PauseClicked;
            PlayerInputRouter.NewGameClicked += NewGameClicked;

            //set states
            pauseControl.Unpause();
        }

        public static void Menu()
        {
            State = AppState.Menu;

            pauseControl.Pause();
            UI.UpdateGameState(UICtxSnapshot());
        }

        private static void NewGameClicked()
        {
            State = AppState.Loading;
            UI.UpdateGameState(UICtxSnapshot());

            pauseControl.Unpause();
            
            Game.StartNewGame();
        }

        public static void StartGameplay()
        {
            State = AppState.Gameplay;
            UI.UpdateGameState(UICtxSnapshot());
            MouseInput.SetInputMode(MouseInputMode.Gameplay);
        }

        private static void PauseClicked()
        {
            Debug.Log("pause clicked");

            if (State == AppState.Gameplay)
                UI.UpdateGameState(UICtxSnapshot());
        }

        private static UIStateContext UICtxSnapshot()
        {
            return new UIStateContext()
            {
                AppState = State,
                HasLiveGame = GameInProgress
            };
        }
    }
}
