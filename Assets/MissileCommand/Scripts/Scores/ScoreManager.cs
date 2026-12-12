using System;

namespace BP.MissileCommand
{
    public class ScoreManager
    {
        private int previousTotalScore = 0;
        public int TotalScore { get; private set; }
        public int MissilesIntercepted { get; private set; }
        public int BombsIntercepted { get; private set; }
        public int MinionsIntercepted { get; private set; }

        private WaveData wave;
        public event Action<int> OnScoreChanged; //transmits the change, but receivers can read the full new score from here.

        #region lifecycle
        public void Initialise()
        {
            AmmoEventBus.OnProjectileTerminated += OnProjectileIntercepted;
        }

        public void Shutdown()
        {
            AmmoEventBus.OnProjectileTerminated -= OnProjectileIntercepted;
        }
        #endregion

        public void StartNewGame(WaveData data)
        {
            wave = data;
            MissilesIntercepted = 0;
            BombsIntercepted = 0;
            MinionsIntercepted = 0;

            previousTotalScore = 0;
            TotalScore = 0;
            ChangeScore(0);
        }

        public void StartNewWave(WaveData data)
        {
            wave = data;
            MissilesIntercepted = 0;
            BombsIntercepted = 0;
            MinionsIntercepted = 0;

            previousTotalScore = TotalScore;
            ChangeScore(TotalScore);
        }

        public void WaveWrapUpCompleted(WaveResult result)
        {
            var totalBonuses = result.FinalScore - TotalScore;
            ChangeScore(totalBonuses);
        }

        #region score logging
        private void OnProjectileIntercepted(TerminationContext ctx)
        {
            
            var type = ctx.Data.AmmoType;
            var change = wave.GetScore(type);
            ChangeScore(change);
            UpdateTally(type, 1);
        }

        private void ChangeScore(int change)
        {
            TotalScore += change;
            OnScoreChanged?.Invoke(change);
        }

        private void UpdateTally(AmmoType type, int increment)
        {
            switch (type)
            {
                case AmmoType.Missile:
                    MissilesIntercepted += increment;
                    break;

                case AmmoType.Bomb:
                    BombsIntercepted += increment;
                    break;

                case AmmoType.Minion:
                    MinionsIntercepted += increment;
                    break;
            }
        }
        #endregion

        #region results
        public void UpdateWaveResult(WaveResult result)
        {
            //score
            result.ScoreBeforeBonuses = TotalScore;

            //tally
            result.MissilesIntercepted = MissilesIntercepted;
            result.BombsIntercepted = BombsIntercepted;
            result.MinionsIntercepted = MinionsIntercepted;

            //bonuses
            result.AmmoBonus = CalculateAmmoBonus(result.RemainingAmmo);
            result.PodsBonus = CalculatePodsBonus(result.RemainingLifePods);

            //calculate total
            result.FinalScore = result.ScoreBeforeBonuses + result.AmmoBonus + result.PodsBonus;

            //award new base
            result.AwardNewLifePod = AwardNewLifePod(result.FinalScore);
        }

        private int CalculateAmmoBonus(int ammo)
        {
            if (ammo <= 0) return 0;

            return GameplayConsts.CalculateAmmoBonus(
                wave.Multiplier,
                ammo
                );
        }

        private int CalculatePodsBonus(int lifepods)
        {
            if (lifepods <= 0) return 0;

            return GameplayConsts.CalculateLifePodBonus(
                wave.Multiplier,
                lifepods
                );
        }

        private bool AwardNewLifePod(int finalScore)
        {
            int podInterval = GameplayConsts.NEW_POD_COST;

            int podsEarned = (finalScore / podInterval)
                - (previousTotalScore / podInterval);

            if (podsEarned > 0) return true;
            return false;
        }
        #endregion
    }
}

