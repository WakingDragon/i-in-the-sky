using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// This class holds all the data needed to calculate a WaveData
    /// </summary>
    [System.Serializable]
    public class WaveDataFactory
    {
        [Header("Debug")]
        public bool useDebugWave = false;
        public bool useDebugTypes = false;
        public int debugWaveIndex = 0;

        [Tooltip("x=Missiles, y=Bombs, z=Minions")]
        public Vector3Int debugAmmo = new Vector3Int(1, 0, 0);
        public float debugAmmoSpeed = 30;

        [field:Header("Basic numbers")]
        [field:SerializeField] public int StartAtIndex { get; private set; } = 0;
        [SerializeField] private float multiplierIncrPower = 0.6f;
        [SerializeField] private int nMinusCap = 7;

        [Header("Missiles")]
        [SerializeField] private float missileIncrAttenuator =0.5f; //works for higher numbers
        [SerializeField] private float missileMinSpeed = 5f;
        [SerializeField] private int missileSplitFirstLevel = 2;
        [SerializeField] private float missileSplitAttenuator = 0.3f;
        [SerializeField] private int missileScoreBase = 80;
        [SerializeField] private int missileScoreMulti = 20;
        [SerializeField] private int missilePurge = 2;

        [Header("Bombs")]
        [SerializeField] private int firstBombLevel = 2;
        [SerializeField] private int lastBombIncrLevel = 14;
        [SerializeField] private int steadyBombCount = 10;
        [SerializeField] private Vector2Int randomBombRange = new Vector2Int(-2, 3);
        [SerializeField] private Vector2 minMaxBombBaseSpeed = new Vector2(2f, 9f);
        [SerializeField] private float minBombSpeedForVariance = 7f;
        [SerializeField] private float maxBombSpeedVariance = 2f;
        [SerializeField] private int bombScoreMulti = 50;
        [SerializeField] private int bombPurge = 5;

        [Header("Minions")]
        [SerializeField] private int maxMinions = 5;
        [SerializeField] private int maxSalvosPerMinion = 2;
        [SerializeField] private int minionScoreMulti = 150;
        [SerializeField] private int minionPurge = 10;

        [Header("Player Ammo")]
        [SerializeField] private Vector2Int minMaxAmmoMod = new Vector2Int(-3,5);
        [SerializeField] private float playerAmmoBaseSpeed = 35f;
        [SerializeField] private float playerAmmoSpeedMulti = 6f;

        [Header("Enemy ammo mgmt")]
        [SerializeField] private int ordnanceAttenuator = 10;
        [SerializeField] private Vector2 minMaxSalvoInterval = new Vector2(1f,7f);
        [SerializeField] private float salvoIntervalFalloff = 0.5f;
        [SerializeField] private int maxMissilesPerSubSalvo = 2;
        [SerializeField] private int maxSalvoSize = 4;


        [Header("Survival Bonuses")]
        [SerializeField] private int rawBaseBonus = 1000;
        [SerializeField] private int rawAmmoUnitBonus = 100;


        public void DebugAutoWaveGeneration(int startIndex, int numberOfRuns)
        {
            for(int i = startIndex; i<(numberOfRuns+1+startIndex); i++)
            {
                var w = CreateWaveData(i);
                Debug.Log($"{w.ToString()}");
            }
        }

        public WaveData CreateWaveData(int index)
        {
            var w = new WaveData();
            if (useDebugWave)
            {
                index = debugWaveIndex;
            }
            w.WaveIndex = index;

            //basics
            int level = index + 1;
            float multiplier = Multi(level);
            float nMinus = Nminus(multiplier);

            //missiles
            w.MissileCount = MissileCount(nMinus, level);
            w.MissileSpeed = MissileSpeed(multiplier, index);
            w.MissileSplitProbability = MissileSplit(multiplier,level);
            w.MissileScore = MissileScore(multiplier);
            w.MissilePurge = missilePurge;

            //bombs
            w.BombCount = BombCount(level);
            w.BaseBombSpeed = BombSpeed(multiplier,index);
            w.BombSpeedVariance = BombSpeedVariance(w.BaseBombSpeed);
            w.BombScore = Mathf.RoundToInt(w.BaseBombSpeed * bombScoreMulti);
            w.BombPurge = bombPurge;

            //minions
            w.MinionCount = MinionCount(multiplier);
            w.MaxMinionDepth = MaxMinionDepthPercent(multiplier);
            w.MinionSpeed = w.MissileSpeed; //lazy control
            w.MaxMinionSalvos = maxSalvosPerMinion;
            w.MinionScore = Mathf.RoundToInt(w.MinionSpeed * minionScoreMulti);
            w.MinionPurge = minionPurge;

            //player
            int ammoMod = PlayerAmmoMod(multiplier);
            w.PlayerAmmo = ammoMod + w.MissileCount + w.BombCount + w.MinionCount;
            w.PlayerAmmoSpeed = PlayerAmmoSpeed(multiplier);

            //enemy ammo mgmt
            w.MaxLiveOrdnance = MaxLiveOrdnance((int)nMinus, index);
            w.SalvoInterval = SalvoInterval(index);
            w.MaxSalvoSize = maxSalvoSize;
            w.MaxMissilesPerSubSalvo = maxMissilesPerSubSalvo;

            //survival bonuses
            w.BaseUnitBonus = (int)(rawBaseBonus * multiplier);
            w.AmmoUnitBonus = (int)(rawAmmoUnitBonus * multiplier);

            if (useDebugWave) ApplyDebugWave(w);

            return w;
        }

        #region debug
        private void ApplyDebugWave(WaveData wave)
        {
            if(useDebugTypes)
            {
                wave.MissileCount = debugAmmo.x;
                wave.BombCount = debugAmmo.y;
                wave.MinionCount = debugAmmo.z;
            }            

            wave.MissileSpeed = debugAmmoSpeed;
            wave.BaseBombSpeed = debugAmmoSpeed;
            wave.MinionSpeed = debugAmmoSpeed;
        }
        #endregion

        #region basic calcs
        private float Multi(int level)
        {
            var a = ToPowerRoundUpAsInt(level, multiplierIncrPower);
            if (a < 1) a = 1;
            return a;
        }

        private float Nminus(float multiplier)
        {
            var a = nMinusCap - multiplier;
            if (a < 0) a = 0;
            return a;
        }
        #endregion 

        #region missiles
        private int MissileCount(float nminus, int level)
        {
            var x = 30 - (3 * nminus) +
                ToPowerRoundUpAsInt(level, missileIncrAttenuator) / 2;
            int y = Mathf.RoundToInt(x);
            if (level > 16) y = y + (level - 16);
            return y;
        }

        private float MissileSpeed(float multiplier, int index)
        {
            var x = missileMinSpeed + ToPowerRoundUpAsInt(multiplier, 0.5f) + Mathf.Pow(index, 0.5f);
            return x;
        }

        private float MissileSplit(float multiplier, int level)
        {
            if (level < missileSplitFirstLevel) return 0f;

            var x = (missileSplitAttenuator + Mathf.Pow(multiplier, 0.5f)) / 10f;
            return x;
        }

        private int MissileScore(float multiplier)
        {
            return Mathf.RoundToInt(missileScoreBase + (multiplier * missileScoreMulti));
        }
        #endregion

        #region bombs
        private int BombCount(int level)
        {
            int count;
            if (level < firstBombLevel) return 0;
            if (level >= lastBombIncrLevel)
            {
                count = steadyBombCount;
            }
            else
            {
                count = level - firstBombLevel;
            }
            return count + RndExtraBombs(count);
        }

        private int RndExtraBombs(int count)
        {
            if (count < 4) return 0;

            return UnityEngine.Random.Range(
                randomBombRange.x, 
                randomBombRange.y);
        }

        private float BombSpeed(float multiplier, int index)
        {
            var x = ToPowerRoundUpAsInt(multiplier, 0.5f) +
                minMaxBombBaseSpeed.x +
                Mathf.Pow((float)index, 0.5f);
            if (x > minMaxBombBaseSpeed.y) x = minMaxBombBaseSpeed.y;
            return x;
        }

        private float BombSpeedVariance(float speed)
        {
            if (speed < minBombSpeedForVariance) return 0f;
            return UnityEngine.Random.Range(0f, maxBombSpeedVariance);
        }

        #endregion

        #region minions
        private int MinionCount(float multiplier)
        {
            var x = (int)Mathf.Clamp(multiplier - 1, 0, maxMinions);
            return x;
        }

        private float MaxMinionDepthPercent(float multiplier)
        {
            var x = Mathf.Clamp(multiplier - 1, 0, 5)/5;
            return x;
        }
        #endregion

        #region player ammo
        private int PlayerAmmoMod(float multiplier)
        {
            return Mathf.Clamp(
                minMaxAmmoMod.y - (int)multiplier,
                minMaxAmmoMod.x, 
                minMaxAmmoMod.y);
        }

        private float PlayerAmmoSpeed(float multiplier)
        {
            return playerAmmoBaseSpeed + multiplier * playerAmmoSpeedMulti;
        }
        #endregion

        #region enemy ammo
        private int MaxLiveOrdnance(int nMinus, int index)
        {
            //was set at 14 with this level and was pretty hard.default 10 looks better
            if (index < ordnanceAttenuator) return ordnanceAttenuator - nMinus;

            return ordnanceAttenuator + (index - ordnanceAttenuator);
        }

        private float SalvoInterval(int index)
        {
            if (index > ordnanceAttenuator) return minMaxSalvoInterval.x;
            return minMaxSalvoInterval.y - 2f - Mathf.Pow(index, salvoIntervalFalloff);
        }
        #endregion

        #region math functions
        public float ToPowerRoundUpAsInt(float val, float pow)
        {
            return (int)Mathf.Ceil(Mathf.Pow(val, pow));
        }
        #endregion
    }


}

