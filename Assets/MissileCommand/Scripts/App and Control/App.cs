using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using Unity.VisualScripting;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class App
    {
        public static GameControl Game { get; private set; }
        private static MissileCommandUIController UI;
        private static PauseController pauseControl;
        private static MasterAsset assets;

        public static bool GameInProgress { get; private set; } = false;
        public static bool IsPaused => pauseControl.IsPaused;

        #region lifecycle
        public static void Initialise(
            GameControl gc,
            MissileCommandUIController ui,
            MasterAsset masterAsset)
        {
            //set refs
            assets = masterAsset;
            UI = ui;
            MetaState.SetAppState(AppState.Initialising);

            //init core modules
            Game = gc;
            Game.Initialise(assets, UI); 
            MouseInput.Initialise();
            MouseInput.SetInputMode(MouseInputMode.UI);

            GameStats.Initialise(); //manages score, infection, player ammo
            Pooler.InitialisePool();

            pauseControl = new PauseController();
            
            UI.Initialize(); //init after gamestats for reg observers
            UI.ShowSplash(MetaState.GetCtx());

            
            
            //Register listeners
            PlayerInputRouter.PauseClicked += PauseClicked;
            PlayerInputRouter.NewGameClicked += NewGameClicked;

            //set states
            pauseControl.Unpause();
        }
        
        public static void Shutdown()
        {
            GameStats.Shutdown();

            PlayerInputRouter.PauseClicked -= PauseClicked;
            PlayerInputRouter.NewGameClicked -= NewGameClicked;
        }
        #endregion

        public static void Menu()
        {
            MetaState.SetAppState(AppState.Menu);

            pauseControl.Pause();
            UI.ShowMenu(MetaState.GetCtx());
        }

        private static void NewGameClicked()
        {
            MetaState.SetAppState(AppState.Loading);
            UI.LoadNewGame(MetaState.GetCtx());

            pauseControl.Unpause();
            
            Game.StartNewGame();
        }

        public static void StartGameplay()
        {
            MetaState.SetAppState(AppState.Gameplay);
            MouseInput.SetInputMode(MouseInputMode.Gameplay);
            UI.StartGameplay(MetaState.GetCtx());
        }

        private static void PauseClicked()
        {
            Debug.Log("pause clicked");

            if (MetaState.ApplicationState == AppState.Gameplay)
                UI.ShowMenu(MetaState.GetCtx());
        }

        
    }
}
