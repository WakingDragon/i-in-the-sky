using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// try starting infection c.750
    /// </summary>
    public class WaveResult
    {
        //core
        public int WaveIndex = 0; 
        public int WaveNumber => WaveIndex + 1;

        //score before bonuses
        public int ScoreBeforeBonuses = 0; 

        //player asset bonuses
        public int RemainingAmmo = 0;
        public int AmmoBonus = 0;
        public int RemainingLifePods = 0;
        public int PodsBonus = 0;

        //tally
        public Tally MissileTally;
        public Tally BombTally;
        public Tally MinionTally;

        //purge
        public float PurgePercentage = 0f; 

        //score after bonuses
        public int FinalScore = 0;

        //award new base
        public bool AwardNewLifePod = false;

        public override string ToString()
        {
            return $"wave result: pods = {RemainingLifePods}, podbonus = {PodsBonus}, score before bonus = {ScoreBeforeBonuses}, final score = {FinalScore}, award pod:{AwardNewLifePod}";
        }

    }
}
