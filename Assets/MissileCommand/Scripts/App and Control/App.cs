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
            
            //Register listeners
            PlayerInputRouter.PauseClicked += PauseClicked;
            PlayerInputRouter.NewGameClicked += NewGameClicked;
            PlayerInputRouter.SettingsClicked += Settings;
            PlayerInputRouter.SettingsDoneClicked += SettingsDone;

            //set states
            pauseControl.Unpause();
        }
        
        public static void Shutdown()
        {
            GameStats.Shutdown();

            PlayerInputRouter.PauseClicked -= PauseClicked;
            PlayerInputRouter.NewGameClicked -= NewGameClicked;
            PlayerInputRouter.SettingsClicked -= Settings;
            PlayerInputRouter.SettingsDoneClicked -= SettingsDone;
        }
        #endregion

        #region menu and settings
        public static void Menu()
        {
            MetaState.SetAppState(AppState.Menu);

            pauseControl.Pause();
            UI.ShowMenu();
        }

        private static void Settings()
        {
            UI.ShowSettings();
        }

        private static void SettingsDone()
        {
            UI.ShowMenu();
        }
        #endregion


        ///when newgame is triggered, app hands off to gamecontrol
        ///gc will then ask UI for timings on the interstitial tween and any other tweens needed (e.g. hud start up)
        #region new game sequence
        private static void NewGameClicked()
        {
            MetaState.SetAppState(AppState.Loading);
            pauseControl.Unpause();
            Game.NewGameTriggered();

            //UI.LoadNewGame(MetaState.GetCtx());            
            //Game.StartNewGame();
        }

        public static void EnableGameplayState()
        {
            MetaState.SetAppState(AppState.Gameplay);
            MouseInput.SetInputMode(MouseInputMode.Gameplay);
        }
        #endregion

        private static void PauseClicked()
        {
            Debug.Log("pause clicked");

            if (MetaState.ApplicationState == AppState.Gameplay)
                UI.ShowMenu();
        }

        
    }
}
