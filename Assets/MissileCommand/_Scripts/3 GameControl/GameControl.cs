using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

namespace BP.MissileCommand
{
    public class GameControl : MonoBehaviour
    {
        public static GameControl Instance { get; private set; }
        private int currentWaveIndex = 0;
        private WaveDataFactory waveFactory;
        public WaveData CurrentWave { get; private set; }
        private SceneryController scenery;
        private Enemy enemy;
        public event Action<LevelState> OnLevelStateChanged;
        private MasterAsset masterAsset;
        private MissileCommandUIController uiManager;
        private PlayerEntity player;
        private Upgrader upgrader;
        private bool isPaused = false; //only for gameplay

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
        }

        public void Initialise(
            MasterAsset master,
            MissileCommandUIController ui
        )
        {
            MetaState.SetLevelState(LevelState.Dormant);
            ClearupPool.InitialiseClearup(new GameObject("Clearup"), Vector3.zero);
            masterAsset = master;

            GlobalLauncher.Initialise(
                masterAsset.BasesRegister, 
                masterAsset.LevelsList.AmmoStore);

            player = new();
            player.Initialise(
                masterAsset.BaseSettings,
                masterAsset.BasesRegister);

            uiManager = ui;
            waveFactory = masterAsset.LevelsList.AutoWaveGenerator;
            scenery = new();

            PlayerInputRouter.PauseClicked += Pause;
            PlayerInputRouter.ContinueGameClicked += Continue;
            PlayerInputRouter.EndWaveContinueBtnClicked += EndWaveContinueBtnClicked;

            upgrader = GetComponent<Upgrader>();
            GameStats.Initialise(masterAsset.RegenFloatTextGradient); //manages score, infection, player ammo
        }

        private void Update()
        {
            //tick the regen manager
            if (!MetaState.GameInProgress || isPaused || MetaState.LevelState != LevelState.Playing) return;
            GameStats.Regen.Tick(Time.deltaTime);
        }

        public void Shutdown()
        {
            player.Shutdown();
            player = null;
            PlayerInputRouter.PauseClicked -= Pause;
            PlayerInputRouter.ContinueGameClicked -= Continue;
            PlayerInputRouter.EndWaveContinueBtnClicked -= EndWaveContinueBtnClicked;

            GlobalLauncher.Shutdown();
        }
        #endregion

        #region new game
        ///when newgame is triggered, app hands off to gamecontrol
        ///gc will then ask UI for timings on the interstitial tween and any other tweens needed (e.g. hud start up)
        public void NewGameTriggered() //handover from App (state=loading)
        {
            StartCoroutine(NewGameSequence());
        }

        private IEnumerator NewGameSequence()
        {
            if(MetaState.GameInProgress)
            {
                yield return BreakdownPreviousGame();
            }
            else
            {
                yield return StartCoroutine(
                uiManager.OpenOverlayAlert("WE CAN REBUILD")
                );
            }

            uiManager.HideMenu();
            uiManager.HideGameplayUI();

            //pass in the level data for this level
            currentWaveIndex = 0;
            CurrentWave = waveFactory.CreateWaveData(currentWaveIndex);

            //set starting stats
            GameStats.StartNewGame(CurrentWave);

            //deploy stuff controllers - first level only
            scenery.CreateScenery(masterAsset.EnvironmentPrefab);

            //tell App we are ready to reveal
            MetaState.SetAppState(AppState.Gameplay);
            MouseInput.SetInputMode(MouseInputMode.Gameplay);

            //player setup
            player.NewGameStarted();
            //TryCreateBase(masterAsset.BaseSettings, masterAsset.BasesRegister);
            //baseBuilder.PrepareNewBase();

            //enemy structures
            TryCreateEnemy(masterAsset);
            enemy.PrepareWave(CurrentWave);

            //activate hud
            uiManager.ShowGameplayUI();

            //reveal
            yield return new WaitForSecondsRealtime(1f);
            yield return StartCoroutine(uiManager.CloseOverlayAlert());
            yield return new WaitForSecondsRealtime(0.5f);

            //trigger gameplay start
            EnablePlay();
        }

        private IEnumerator BreakdownPreviousGame()
        {
            //tell App we are loading
            MetaState.SetAppState(AppState.Loading);

            PlayerInputRouter.DisableFiring();
            enemy.Disable();

            yield return StartCoroutine(
                uiManager.OpenOverlayAlert("THIS TIME PERHAPS...")
                );

            MouseInput.SetInputMode(MouseInputMode.UI);
            uiManager.HideMenu();
            uiManager.HideGameplayUI();

            //clear up all projectiles/fx/etc
            ClearupPool.ClearUp();

            //clear scenery
            scenery.ClearScenery();

            //base automatically cleans itself up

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
        public void EnablePlay()
        {
            Time.timeScale = 1f;
            uiManager.ShowGameplayUI();
            MetaState.SetLevelState(LevelState.Playing);
            OnLevelStateChanged?.Invoke(LevelState.Playing);
            MetaState.SetHasLiveGame(true);
            MouseInput.SetInputMode(MouseInputMode.Gameplay);
            PlayerInputRouter.EnableFiring();
            enemy.Enable();
            isPaused = false;
        }

        public void Pause()
        {
            PlayerInputRouter.DisableFiring();
            MouseInput.SetInputMode(MouseInputMode.UI);
            isPaused = true;
            StartCoroutine(PauseSequence());            
        }

        private IEnumerator PauseSequence()
        {
            Time.timeScale = 0f;
            uiManager.HideGameplayUI();
            yield return new WaitForSecondsRealtime(0.2f);
            uiManager.ShowMenu();
        }

        public void Continue()
        {
            StartCoroutine(ContinueSequence());
        }

        private IEnumerator ContinueSequence()
        {
            uiManager.ShowGameplayUI();
            uiManager.HideMenu();
            yield return new WaitForSecondsRealtime(0.2f);
            MouseInput.SetInputMode(MouseInputMode.Gameplay);
            PlayerInputRouter.EnableFiring();
            Time.timeScale = 1f;
            isPaused = false;
        }
        #endregion

        #region new wave
        public void StartNewWave()
        {
            MetaState.SetLevelState(LevelState.SettingUp);

            currentWaveIndex++;
            CurrentWave = waveFactory.CreateWaveData(currentWaveIndex);

            GameStats.StartNewWave(CurrentWave);

            //scenery - make any changes to scenery?

            player.PrepareForNewWave(CurrentWave);

            enemy.PrepareWave(CurrentWave);

            //trigger gameplay start
            StartCoroutine(uiManager.OpenNextWave(currentWaveIndex,EnablePlay));
        }

        
        #endregion

        #region wave completion
        public void OnWaveCompleted()
        {
            PlayerInputRouter.DisableFiring();
            enemy.Disable();
            MetaState.SetLevelState(LevelState.Completing);
            OnLevelStateChanged?.Invoke(LevelState.Completing);

            var result = WaveResultFactory.CreateWaveResult(
                CurrentWave,
                player
                );

            StartCoroutine(WaveCompleteSequence(result));
        }

        private IEnumerator WaveCompleteSequence(WaveResult result)
        {

            MouseInput.SetInputMode(MouseInputMode.UI);

            //show and do wrap up
            var start = DOTween.Sequence();                
            start.Append(uiManager.GetEndWaveSequenceStart(result));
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
            close.Append(uiManager.GetEndWaveSequenceFinish());
            yield return close.WaitForCompletion();

            //prepare upgrade offer
            var inclBaseRepair = player.Builder.DoAnyPodsNeedRepair();
            var offer = upgrader.PrepareOffer(currentWaveIndex, inclBaseRepair);

            //show upgrader
            var start = DOTween.Sequence();
            start.Append(uiManager.GetUpgradeSequenceStart(offer));
            start.AppendInterval(1f);
            yield return start.WaitForCompletion();

        }

        private void UpgradeSelected()
        {
            StartCoroutine(ImplementUpgradesAndTriggerNewWave());
        }

        private IEnumerator ImplementUpgradesAndTriggerNewWave()
        {
            //close menus, await anims
            
            yield return null;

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
            PlayerInputRouter.DisableFiring();
            enemy.Disable();

            yield return StartCoroutine(
                uiManager.OpenOverlayAlert(msg)
                );

            MetaState.SetHasLiveGame(false);
            MetaState.SetAppState(AppState.Menu);
            MetaState.SetHasLiveGame(false);

            //clear up all projectiles/fx/etc
            ClearupPool.ClearUp();

            //clear scenery
            scenery.ClearScenery();

            MouseInput.SetInputMode(MouseInputMode.UI);
            uiManager.ShowMenu();
            uiManager.HideGameplayUI();

            yield return new WaitForSecondsRealtime(1f);
            yield return StartCoroutine(uiManager.CloseOverlayAlert());
        }
        #endregion

    }
}
