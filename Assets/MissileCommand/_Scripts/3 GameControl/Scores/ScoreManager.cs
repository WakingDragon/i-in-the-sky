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

            int change;
            switch (type)
            {
                case AmmoType.Missile:
                    change = wave.MissileScore;
                    break;

                case AmmoType.Bomb:
                    change = wave.BombScore;
                    break;

                case AmmoType.Minion:
                    change = wave.MinionScore;
                    break;

                default:
                    change = wave.MissileScore;
                    break;
            }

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
                case AmmoType.SplitMissile:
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
            UpdateTallies(result);

            //bonuses
            result.AmmoBonus = CalculateAmmoBonus(result.RemainingAmmo);
            result.PodsBonus = CalculatePodsBonus(result.RemainingLifePods);

            //calculate total
            result.FinalScore = result.ScoreBeforeBonuses + result.AmmoBonus + result.PodsBonus;

            //award new base
            result.AwardNewLifePod = AwardNewLifePod(result.FinalScore);
        }

        private void UpdateTallies(WaveResult result)
        {
            //missiles
            result.MissileTally = new Tally()
            {
                Launched = wave.MissileCount,
                Intercepted = MissilesIntercepted,
                Score = MissilesIntercepted * wave.MissileScore,
                Purge = MissilesIntercepted * wave.MissilePurge
            };

            //bombs
            result.BombTally = new Tally()
            {
                Launched = wave.BombCount,
                Intercepted = BombsIntercepted,
                Score = BombsIntercepted * wave.BombScore,
                Purge = BombsIntercepted * wave.BombPurge
            };

            //minions
            result.MinionTally = new Tally()
            {
                Launched = wave.MinionCount,
                Intercepted = MinionsIntercepted,
                Score = MinionsIntercepted * wave.MinionScore,
                Purge = MinionsIntercepted * wave.MinionPurge
            };
        }

        private int CalculateAmmoBonus(int ammo)
        {
            if (ammo <= 0) return 0;

            return wave.AmmoUnitBonus * ammo;
        }

        private int CalculatePodsBonus(int lifepods)
        {
            if (lifepods <= 0) return 0;

            return wave.BaseUnitBonus * lifepods;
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

