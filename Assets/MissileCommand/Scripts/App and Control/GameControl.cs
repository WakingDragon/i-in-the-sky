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
        private Levels levels;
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
            levels = masterAsset.LevelsList;
            scenery = new();
        }
        #endregion

        #region new game
        public void StartNewGame() //TODO - animate this and use timings
        {
            ClearPreviousGame();

            //pass in the level data for this level
            currentWaveIndex = 0;
            levels.Initialise();
            CurrentWave = levels.GetWave(currentWaveIndex);

            //set starting stats
            GameStats.StartNewGame(CurrentWave);

            //deploy stuff controllers - first level only
            scenery.CreateScenery(masterAsset.EnvironmentPrefab);

            //tell App we are ready to reveal
            App.StartGameplay();

            //base setup
            CreateBase(masterAsset);
            baseManager.PrepareNewBase(CurrentWave);

            //enemy structures
            CreateEnemy(masterAsset);
            enemy.PrepareWave(CurrentWave);

            //animate in what we need to animate? this is nicer than - first level version and later level versions

            //trigger gameplay start            
            MetaState.SetLevelState(LevelState.Playing);
            OnLevelStateChanged?.Invoke(LevelState.Playing);
            MetaState.SetHasLiveGame(true);
            enemy.Enable();
        }

        private void CreateBase(MasterAsset master)
        {
            baseManager = Pooler.Acquire<BaseManager>(master.BaseManagerPrefab.gameObject, Vector3.zero, Quaternion.identity, null);
            baseManager.gameObject.name = "Base";
            baseManager.Initialise(master);
        }

        private void CreateEnemy(MasterAsset master)
        {
            enemy = Pooler.Acquire<Enemy>(master.EnemyPrefab.gameObject, Vector3.zero, Quaternion.identity, null);
            enemy.gameObject.name = "Enemy";
            enemy.Initialise(master);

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
            CurrentWave = levels.GetWave(currentWaveIndex);

            GameStats.StartNewWave(CurrentWave);

            //scenery - make any changes to scenery?

            //baseManager - animate in restored base if necessary

            enemy.PrepareWave(CurrentWave);

            //trigger gameplay start            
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

            var result = GetWaveResult();
            Debug.Log($"result:{result.ToString()}");
            StartCoroutine(WaveCompleteSequence(result));
            
        }

        private WaveResult GetWaveResult()
        {
            WaveResult result = new WaveResult();

            //wave data
            result.WaveIndex = CurrentWave.WaveIndex;
            result.Multiplier = CurrentWave.Multiplier;

            //bases remaining
            baseManager.CalculateLifePodsBonus(result);

            //score, infection, ammo
            GameStats.UpdateWaveResult(result);

            Debug.Log($"{result.ToString()}");
            return result;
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
