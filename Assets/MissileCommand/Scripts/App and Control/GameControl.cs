using BP.Core.Foundation.Pooling;
using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

namespace BP.MissileCommand
{
    public class GameControl : MonoBehaviour
    {
        private int currentWaveIndex = 0;
        private WaveDataFactory waveFactory;
        public WaveData CurrentWave { get; private set; }
        private SceneryController scenery;
        private Enemy enemy;
        private BaseManager baseManager;
        public event Action<LevelState> OnLevelStateChanged;
        private MasterAsset masterAsset;
        private MissileCommandUIController uiManager;
        private WaveCompleteUI waveCompleteUI;

        #region lifecycle
        public void Initialise(
            MasterAsset master,
            MissileCommandUIController ui
        )
        {
            MetaState.SetLevelState(LevelState.Dormant);
            masterAsset = master;
            uiManager = ui;
            waveFactory = masterAsset.LevelsList.AutoWaveGenerator;
            scenery = new();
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
            yield return StartCoroutine(uiManager.OpenInterstitial(
                "WE CAN REBUILD"
                ));

            ClearPreviousGame();

            //pass in the level data for this level
            currentWaveIndex = 0;
            CurrentWave = waveFactory.CreateWaveData(currentWaveIndex);

            //set starting stats
            GameStats.StartNewGame(CurrentWave);

            //deploy stuff controllers - first level only
            scenery.CreateScenery(masterAsset.EnvironmentPrefab);

            //tell App we are ready to reveal
            App.EnableGameplayState();

            //reveal
            yield return StartCoroutine(uiManager.CloseInterstitial());

            //base setup
            CreateBase(masterAsset.BaseSettings, masterAsset.BasesRegister);
            baseManager.PrepareNewBase();

            //enemy structures
            CreateEnemy(masterAsset);
            enemy.PrepareWave(CurrentWave);

            //trigger gameplay start
            uiManager.ToggleReticule(true);
            MetaState.SetLevelState(LevelState.Playing);
            OnLevelStateChanged?.Invoke(LevelState.Playing);
            MetaState.SetHasLiveGame(true);
            enemy.Enable();

        }

        private void CreateBase(
            BaseSettings newBaseSettings,
            BaseTargetsRegister newBaseRegister)
        {
            baseManager = Pooler.Acquire<BaseManager>(newBaseSettings.BaseManagerPrefab.gameObject, Vector3.zero, Quaternion.identity, null);
            baseManager.gameObject.name = "Base";
            baseManager.Initialise(newBaseSettings, newBaseRegister);
        }

        private void CreateEnemy(MasterAsset master)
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

        private void ClearPreviousGame()
        {
            if(enemy != null) enemy.Disable();
            scenery.ClearScenery();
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

            //baseManager - animate in restored base if necessary

            enemy.PrepareWave(CurrentWave);

            //trigger gameplay start            
            StartCoroutine(uiManager.OpenNextWave(currentWaveIndex,EnablePlay));
        }

        public void EnablePlay()
        {
            uiManager.ToggleReticule(true);
            MetaState.SetLevelState(LevelState.Playing);
            OnLevelStateChanged?.Invoke(LevelState.Playing);
            MetaState.SetHasLiveGame(true);
            enemy.Enable();
        }
        #endregion

        #region wave completion
        public void OnWaveCompleted()
        {
            enemy.Disable();
            MetaState.SetLevelState(LevelState.Completing);
            OnLevelStateChanged?.Invoke(LevelState.Completing);

            var result = WaveResultFactory.CreateWaveResult(
                CurrentWave,
                baseManager
                );

            StartCoroutine(WaveCompleteSequence(result));
            
        }

        private IEnumerator WaveCompleteSequence(WaveResult result)
        {
            //show and do wrap up
            var start = DOTween.Sequence();                
            start.Append(uiManager.GetEndWaveSequenceStart(result));
            start.AppendInterval(2f);
            yield return start.WaitForCompletion();

            //Debug.Log($"presented:{result.ToString()}");

            //close wrap up
            var close = DOTween.Sequence();
            close.Append(uiManager.GetEndWaveSequenceFinish());
            yield return close.WaitForCompletion();

            OnWaveWrapUpCompleted(result);
        }

        public void OnWaveWrapUpCompleted(WaveResult result)
        {
            GameStats.WaveWrapUpCompleted(result);

            StartNewWave();
        }
        #endregion

    }
}
