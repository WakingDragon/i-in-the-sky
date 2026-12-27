namespace BP.MissileCommand
{
    public class WaveData
    {
        public int WaveIndex;

        #region multis
        public float Multiplier;
        public float Nminus;
        #endregion

        #region missiles
        public int MissileCount = 12;
        public float MissileSpeed = 5;
        public float MissileSplitProbability = 0.1f;
        public int MissileScore = 80;
        public int MissilePurge = 1;
        #endregion

        #region bombs
        public int BombCount = 1;
        public float BaseBombSpeed = 10f;
        public float BombSpeedVariance = 0f;
        public int BombScore = 80;
        public int BombPurge = 1;
        #endregion

        #region minions
        public int MinionCount = 0;
        public float MaxMinionDepth = 0f;
        public float MinionSpeed = 5;
        public int MaxMinionSalvos = 2;
        public int MinionScore = 1;
        public int MinionPurge = 1;
        #endregion

        #region player ammo
        public int PlayerAmmo = 10;
        public float PlayerAmmoSpeed = 20f;
        #endregion

        #region enemy ammo
        public int MaxLiveOrdnance = 5;
        public float SalvoInterval = 1f;
        public int MaxSalvoSize = 4;
        public int MaxMissilesPerSubSalvo = 2;
        #endregion

        #region bonuses
        public int BaseUnitBonus = 100;
        public int AmmoUnitBonus = 1;
        #endregion

        public override string ToString()
        {
            //return $"Wave{WaveIndex}/Lvl{WaveIndex + 1}:MaxLiveOrdnance={MaxLiveOrdnance},PlayerAmmoSpd={PlayerAmmoSpeed},missiles={MissileSpeed},bombs={BaseBombSpeed},minions={MinionSpeed}";
            return $"[{WaveIndex}] maxOrd={MaxLiveOrdnance}, multi={Multiplier}, nminus={Nminus}, SalvoInterval={SalvoInterval},bombs={BombCount}";
        }
    }

    

}

