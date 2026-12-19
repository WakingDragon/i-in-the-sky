using System;

namespace BP.MissileCommand
{
    public static class GameStats
    {
        public static PlayerAmmoCount PlayerAmmo { get; private set; }
        public static InfectionManager Infection { get; private set; }
        public static ScoreManager Score { get; private set; }

        #region lifecycle
        public static void Initialise()
        {
            PlayerAmmo = new PlayerAmmoCount();
            Infection = new InfectionManager();
            Score = new ScoreManager();

            Infection.Initialise();
            Score.Initialise();
        }

        public static void Shutdown()
        {
            Infection.Shutdown();
            Score.Shutdown();

            PlayerAmmo = null;
            Infection = null;
            Score = null;
        }
        #endregion

        public static void StartNewGame(WaveData wave)
        {
            PlayerAmmo.SetNewWave(wave.PlayerAmmo);
            Infection.StartNewGame(wave);
            Score.StartNewGame(wave);
        }

        public static void StartNewWave(WaveData wave)
        {
            PlayerAmmo.SetNewWave(wave.PlayerAmmo);
            Infection.StartNewWave(wave);
            Score.StartNewWave(wave);
        }

        public static void UpdateWaveResult(WaveResult result)
        {
            Infection.UpdateWaveResult(result);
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
