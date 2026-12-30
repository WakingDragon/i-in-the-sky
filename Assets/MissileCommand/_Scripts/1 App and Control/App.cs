using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;

namespace BP.MissileCommand
{
    public static class App
    {
        public static GameControl Game { get; private set; }
        private static MissileCommandUIController UI;
        private static MasterAsset assets;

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

            //GameStats.Initialise(); //manages score, infection, player ammo
            Pooler.InitialisePool();
            
            UI.Initialize(); //init after gamestats for reg observers            
            
            //Register listeners
            PlayerInputRouter.NewGameClicked += NewGameClicked;

            //start UI transition to menu
            MetaState.SetAppState(AppState.Menu);
            UI.FirstMenuTransition();
        }
        
        public static void Shutdown()
        {
            Game.Shutdown();
            GameStats.Shutdown();
            
            PlayerInputRouter.NewGameClicked -= NewGameClicked;
        }
        #endregion


        ///when newgame is triggered, app hands off to gamecontrol
        ///gc will then ask UI for timings on the interstitial tween and any other tweens needed (e.g. hud start up)
        #region new game sequence
        private static void NewGameClicked()
        {
            MetaState.SetAppState(AppState.Loading);
            Game.NewGameTriggered();
        }
        #endregion

        
    }
}
