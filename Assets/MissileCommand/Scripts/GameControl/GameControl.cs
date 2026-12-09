using BP.Core.Foundation.Pooling;
using BP.Core.InputSystem.MouseOnly;
using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class GameControl
    {
        public LevelState State { get; private set; }
        private int currentWaveIndex = 0;
        private Levels levels;
        private AttackWaves currentWave;
        private SceneryController scenery;
        private Enemy enemy;
        private BaseManager baseManager;
        public event Action<LevelState> OnLevelStateChanged;
        private MasterAsset masterAsset;

        public GameControl(
            MasterAsset master
        )
        {
            State = LevelState.Dormant;
            masterAsset = master;
            levels = masterAsset.LevelsList;
            scenery = new();
        }

        public void StartNewGame() //TODO - animate this and use timings
        {
            ClearPreviousGame();

            //pass in the level data for this level
            currentWaveIndex = 0;
            levels.Initialise();
            currentWave = levels.GetWave(currentWaveIndex);

            //set starting stats
            HUDStats.ResetStats();

            //deploy stuff controllers - first level only
            scenery.CreateScenery(currentWave.Environment);
            CreateBase(masterAsset);
            baseManager.PrepareNewBase();
            CreateEnemy(masterAsset);
            enemy.PrepareWave(currentWave);


            //tell App we are ready to reveal

            //enemy structures

            //base setup

            //animate in what we need to animate? this is nicer than - first level version and later level versions

            //trigger gameplay mode in app
            App.StartGameplay();
            State = LevelState.Playing;
            OnLevelStateChanged?.Invoke(State);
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

    }
}
