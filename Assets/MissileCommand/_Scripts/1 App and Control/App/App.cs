using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class App
    {
        //new
        public static AppUI appUI; //internalise these references!
        private static AppGameWrapper gameWrapper;
        public static AppInputRouter Input { get; private set; }

        //state
        public static bool GameInProgress = false;
        public static AppState State = AppState.None;
        public static bool IsPaused = false;
       

        //old
        public static GameControl Game { get; private set; }
        private static MasterAsset assets;

        #region lifecycle
        public static void Initialise(
            AppUI ui,
            AppGameWrapper game)
        {
            State = AppState.Initialising;

            appUI = ui;
            gameWrapper = game;
            Input = new AppInputRouter();
            Input.Initialise(MouseInputMode.UI); //sets up mouse input system too
        }

        public static void Activate()
        {
            Pooler.InitialisePool(); //-> GC? that should probably decide if Pool is needed
            appUI.Initialize();
            gameWrapper.Initialise();

            Input.NewGameClicked += NewGameClicked;

            appUI.SplashToMenu();
            State = AppState.Menu;
        }
        
        public static void Shutdown()
        {
            Input.NewGameClicked -= NewGameClicked;

            gameWrapper.Shutdown();

            Input = null;
            gameWrapper = null;
            appUI = null;
        }
        #endregion


        #region pause control
        public static void PauseSystem()
        {
            Time.timeScale = 0f;
            IsPaused = true;
        }

        public static void UnpauseSystem()
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }

        public static void ShowPauseMenu()
        {
            appUI.ShowMenu();
        }
        #endregion

        ///when newgame is triggered, app hands off to gamecontrol
        ///gc will then ask UI for timings on the interstitial tween and any other tweens needed (e.g. hud start up)
        #region start game sequence
        private static void NewGameClicked()
        {
            State = AppState.Loading;
            gameWrapper.StartNewGame(CloseMenuForGameplay);
        }

        public static void CloseMenuForGameplay()
        {
            State = AppState.Gameplay;
            appUI.HideMenu();
        }
        #endregion

        #region end game sequence
        public static void GameOverRevertToMenu()
        {
            State = AppState.Menu;
            appUI.ShowMenu();
        }
        #endregion


    }
}
