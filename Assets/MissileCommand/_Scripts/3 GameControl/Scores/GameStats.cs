using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class GameStats
    {
        public static PlayerAmmoCount PlayerAmmo { get; private set; }
        public static RegenManager Regen { get; private set; }
        public static ScoreManager Score { get; private set; }

        #region lifecycle
        public static void Initialise(Gradient regenFloatTextCol)
        {
            PlayerAmmo = new PlayerAmmoCount();
            Regen = new RegenManager();
            Score = new ScoreManager();

            Regen.Initialise(regenFloatTextCol);
            Score.Initialise();
        }

        public static void Shutdown()
        {
            Regen.Shutdown();
            Score.Shutdown();

            PlayerAmmo = null;
            Regen = null;
            Score = null;
        }
        #endregion

        public static void StartNewGame(WaveData wave)
        {
            PlayerAmmo.SetNewWave(wave.PlayerAmmo);
            Regen.StartNewGame(wave);
            Score.StartNewGame(wave);
        }

        public static void StartNewWave(WaveData wave)
        {
            PlayerAmmo.SetNewWave(wave.PlayerAmmo);
            Regen.StartNewWave(wave);
            Score.StartNewWave(wave);
        }

        public static void UpdateWaveResult(WaveResult result)
        {
            Regen.UpdateWaveResult(result);
            PlayerAmmo.UpdateWaveResult(result);

            //do last: calcs bonuses
            Score.UpdateWaveResult(result);
        }

        public static void WaveWrapUpCompleted(WaveResult result)
        {
            Score.WaveWrapUpCompleted(result);
        }
    }
}
