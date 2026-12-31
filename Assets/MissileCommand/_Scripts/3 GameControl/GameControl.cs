using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

namespace BP.MissileCommand
{
    public class GameControl : AppGameWrapper
    {
        public static GameControl Instance { get; private set; }

        [Header("Assets")]
        [SerializeField] private MasterAsset masterAsset;
        private GameUI gameUI;
        public GameInputRouter Input { get; private set; }

        private GameplayState state;
        private bool GameInProgress => App.GameInProgress;
        public void SetGameInProgress(bool isTrue) => App.GameInProgress = isTrue;
        private bool isPaused => App.IsPaused; 
        public event Action<GameplayState> OnLevelStateChanged;

        //other stuff
        private int currentWaveIndex = 0;
        private WaveDataFactory waveFactory;
        public WaveData CurrentWave { get; private set; }
        private SceneryController scenery;
        private Enemy enemy;
        //private MissileCommandUIController appUI;
        private PlayerEntity player;
        private Upgrader upgrader;
        

        #region lifecycle
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                Instance = this;
            }

            gameUI = GetComponent<GameUI>();
            upgrader = GetComponent<Upgrader>();
        }

        public override void Initialise() 
        {
            state = GameplayState.Dormant;
            Input = new GameInputRouter();
            ClearupPool.InitialiseClearup(new GameObject("Clearup"), Vector3.zero);

            GameStats.Initialise(masterAsset.RegenFloatTextGradient); //manages score, infection, player ammo
            GlobalLauncher.Initialise(
                masterAsset.BasesRegister,
                masterAsset.LevelsList.AmmoStore);

            player = new();
            player.Initialise(
                masterAsset.BaseSettings,
                masterAsset.BasesRegister,
                upgrader);

            gameUI.Initialize();

            waveFactory = masterAsset.LevelsList.AutoWaveGenerator;
            

            scenery = new();

            App.Input.PauseClicked += PauseGame;
            App.Input.ContinueGameClicked += ContinueGame;
            Input.EndWaveContinueBtnClicked += EndWaveContinueBtnClicked;
            Input.UpgradeSelected += UpgradeSelected;
        }

        private void Update()
        {
            //tick the regen manager
            if (state != GameplayState.Playing || App.IsPaused) return;

            GameStats.Regen.Tick(Time.deltaTime);
        }

        public override void Shutdown()
        {
            player.Shutdown();
            player = null;

            if (App.Input != null)
            {
                App.Input.PauseClicked -= PauseGame;
                App.Input.ContinueGameClicked -= ContinueGame;
            }

            Input.EndWaveContinueBtnClicked -= EndWaveContinueBtnClicked;
            Input.UpgradeSelected -= UpgradeSelected;

            GameStats.Shutdown();

            GlobalLauncher.Shutdown();
        }
        #endregion

        #region new game
        public override void StartNewGame(Action onReadyToCloseAppMenu) 
        {
            state = GameplayState.SettingUp;
            StartCoroutine(NewGameSequence(onReadyToCloseAppMenu));
        }

        private IEnumerator NewGameSequence(Action onReadyToCloseAppMenu)
        {
            SetUIInputMode(); 
            yield return OpenOverlay("FOR A BETTER WORLD!");
            onReadyToCloseAppMenu.Invoke();

            if(GameInProgress) //breakdown previous game
            {
                enemy.Disable();
                ClearupPool.ClearUp();
                scenery.ClearScenery();
                //are there other things that need explicit resetting?
            }

            gameUI.HideGameplayUI();

            //pass in the level data for this level
            currentWaveIndex = 0;
            CurrentWave = waveFactory.CreateWaveData(currentWaveIndex);

            //set starting stats
            GameStats.StartNewGame(CurrentWave);

            scenery.CreateScenery(masterAsset.EnvironmentPrefab);
            player.NewGameStarted();

            //enemy structures
            TryCreateEnemy(masterAsset);
            enemy.PrepareWave(CurrentWave);

            //activate hud
            gameUI.ShowGameplayUI();
            
            //reveal
            yield return new WaitForSecondsRealtime(1f);
            yield return CloseOverlay();
            yield return new WaitForSecondsRealtime(0.5f);

            //trigger gameplay start
            EnablePlay(); //includes gameplay input
        }

        private Coroutine OpenOverlay(string text)
        {
            return StartCoroutine(
                gameUI.OpenOverlayAlert(text));
        }

        private Coroutine CloseOverlay()
        {
            return StartCoroutine(gameUI.CloseOverlayAlert());
        }

        private void TryCreateEnemy(MasterAsset master)
        {
            if(enemy == null)
            {
                enemy = Pooler.Acquire<Enemy>(
                master.EnemySettings.EnemyPrefab.gameObject,
                Vector3.zero,
                Quaternion.identity,
                null);
                enemy.gameObject.name = "Enemy";
                enemy.Initialise(
                    master.LaunchZone,
                    master.BasesRegister,
                    master.LevelsList.AmmoStore);
            }            
        }
        #endregion

        #region play/stop/pause
        private void SetUIInputMode()
        {
            Input.DisableFiring();
            App.Input.SetUIMode();
        }

        private void SetGameplayInputMode()
        {
            App.Input.SetGameplayMode();
            Input.EnableFiring();
        }

        public void EnablePlay()
        {
            App.UnpauseSystem();
            gameUI.ShowGameplayUI();
            state = GameplayState.Playing;
            OnLevelStateChanged?.Invoke(state);
            SetGameInProgress(true);
            SetGameplayInputMode();
            enemy.Enable();
        }

        public override void PauseGame() => StartCoroutine(PauseSequence());

        private IEnumerator PauseSequence()
        {
            enemy.Disable();
            App.PauseSystem();
            App.ShowPauseMenu();
            SetUIInputMode();
            gameUI.HideGameplayUI();
            yield return new WaitForSecondsRealtime(0.2f);
            App.appUI.ShowMenu();
        }

        public override void ContinueGame() => StartCoroutine(ContinueSequence());
        
        private IEnumerator ContinueSequence()
        {
            gameUI.ShowGameplayUI();
            App.CloseMenuForGameplay();
            yield return new WaitForSecondsRealtime(0.2f);
            App.UnpauseSystem();
            SetGameplayInputMode();
            enemy.Enable();
        }
        #endregion

        #region new wave
        public void StartNewWave()
        {
            MetaState.SetLevelState(GameplayState.SettingUp);

            currentWaveIndex++;
            CurrentWave = waveFactory.CreateWaveData(currentWaveIndex);

            GameStats.StartNewWave(CurrentWave);

            //scenery - make any changes to scenery?

            player.PrepareForNewWave(CurrentWave);

            enemy.PrepareWave(CurrentWave);

            //trigger gameplay start
            StartCoroutine(gameUI.OpenNextWave(currentWaveIndex,EnablePlay));
        }

        
        #endregion

        #region wave completion
        public void OnWaveCompleted()
        {
            Input.DisableFiring();
            enemy.Disable();
            MetaState.SetLevelState(GameplayState.Completing);
            OnLevelStateChanged?.Invoke(GameplayState.Completing);

            var result = WaveResultFactory.CreateWaveResult(
                CurrentWave,
                player
                );

            StartCoroutine(WaveCompleteSequence(result));
        }

        private IEnumerator WaveCompleteSequence(WaveResult result)
        {

            App.Input.SetInputMode(MouseInputMode.UI);

            //show and do wrap up
            var start = DOTween.Sequence();                
            start.Append(gameUI.GetEndWaveSequenceStart(result));
            start.AppendInterval(1f);
            yield return start.WaitForCompletion();

            //Debug.Log($"presented:{result.ToString()}");
            GameStats.WaveWrapUpCompleted(result);

        }


        //close the panel and gets set for upgrades
        private void EndWaveContinueBtnClicked()
        {
            StartCoroutine(TriggerUpgrades());
        }

        private IEnumerator TriggerUpgrades()
        {
            //close wrap up
            var close = DOTween.Sequence();
            close.Append(gameUI.GetEndWaveSequenceFinish());
            yield return close.WaitForCompletion();

            //prepare upgrade offer
            var inclBaseRepair = player.Builder.DoAnyPodsNeedRepair();
            var offer = upgrader.PrepareOffer(currentWaveIndex, inclBaseRepair);

            //show upgrader
            var start = DOTween.Sequence();
            start.Append(gameUI.GetUpgradeSequenceStart(offer));
            start.AppendInterval(1f);
            yield return start.WaitForCompletion();

        }

        private void UpgradeSelected(UpgradeData data)
        {
            StartCoroutine(ImplementUpgradesAndTriggerNewWave(data));
        }

        private IEnumerator ImplementUpgradesAndTriggerNewWave(UpgradeData data)
        {
            upgrader.LogSelectedOffer(data);
            gameUI.CloseUpgradePanel();
            yield return new WaitForSecondsRealtime(0.5f);
            yield return player.ApplyUpgrade(data); 
            
            StartNewWave();
        }
        #endregion

        #region win/lose
        public void GameOverLostCheck(out bool hasLost)
        {
            hasLost = player.IsGameOverLost();
            if (hasLost)
            {
                StartCoroutine(GameOverSequence("YOU DIED"));
                
            }

        }

        public void GameOverWonCheck(out bool hasWon)
        {
            hasWon = GameStats.Regen.RegenComplete;
            if (hasWon)
            {
                StartCoroutine(GameOverSequence("YOU WON"));
            }
        }

        private IEnumerator GameOverSequence(string msg)
        {
            Time.timeScale = 0f;
            Input.DisableFiring();
            enemy.Disable();

            yield return StartCoroutine(
                gameUI.OpenOverlayAlert(msg)
                );

            MetaState.SetHasLiveGame(false);
            MetaState.SetAppState(AppState.Menu);
            MetaState.SetHasLiveGame(false);

            //clear up all projectiles/fx/etc
            ClearupPool.ClearUp();

            //clear scenery
            scenery.ClearScenery();

            App.Input.SetInputMode(MouseInputMode.UI);
            App.appUI.ShowMenu();
            gameUI.HideGameplayUI();

            yield return new WaitForSecondsRealtime(1f);
            yield return StartCoroutine(gameUI.CloseOverlayAlert());
        }
        #endregion

    }
}
