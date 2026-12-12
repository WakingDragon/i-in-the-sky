using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class WaveData
    {
        public int WaveIndex { get; private set; }

        //player
        public int PlayerAmmoMod = 0;
        public int Multiplier = 1;

        //general enemy
        public int MaxLiveOrdnance = 5;
        public float SalvoInterval = 5f;

        //missiles
        public ProjectileData MissileData;
        public int MissileCount = 10;
        public float MissileSpeed = 5f;
        public float MissileSplitChance = 0f;
        public int MaxMissileSalvo = 3;

        //bombs
        public ProjectileData BombData;
        public int BombCount = 0;
        public float BombSpeed = 5f;
        public int MaxBombSalvo = 1;

        //minions
        public GameObject MinionPrefab;
        public int MinionCount = 0;
        public float MinionSpeed = 5f;
        public int MaxMinionLaunchAttempts = 1;

        #region constructors
        public void SetIndex(int index) => WaveIndex = index;

        public void InjectData(WaveData w) //copies the injected values to this
        {
            WaveIndex = w.WaveIndex;

            PlayerAmmoMod = w.PlayerAmmoMod;
            Multiplier = w.Multiplier;
            
            MaxLiveOrdnance = w.MaxLiveOrdnance;
            SalvoInterval = w.SalvoInterval;
            
            MissileData = w.MissileData;
            MissileCount = w.MissileCount;
            MissileSpeed = w.MissileSpeed;
            MissileSplitChance = w.MissileSplitChance;
            MaxMissileSalvo = w.MaxMissileSalvo;

            BombData = w.BombData;
            BombCount = w.BombCount;
            BombSpeed = w.BombSpeed;
            MaxBombSalvo = w.MaxBombSalvo;

            MinionPrefab = w.MinionPrefab;
            MinionCount = w.MinionCount;
            MinionSpeed = w.MinionSpeed;
            MaxMinionLaunchAttempts = w.MaxMinionLaunchAttempts;
        }
        #endregion

        #region value fetchers
        public int GetPlayerAmmo()
        {
            return PlayerAmmoMod +
                MissileCount +
                BombCount +
                MinionCount;
        }

        public int GetScore(AmmoType type)
        {
            switch (type)
            {
                case AmmoType.Missile:
                    return 20 * Mathf.RoundToInt(MissileSpeed);

                case AmmoType.Bomb:
                    return 50 * Mathf.RoundToInt(BombSpeed);

                case AmmoType.Minion:
                    return 150 * Mathf.RoundToInt(MinionSpeed);
            }
            return 0;
        }

        public int GetInfection(AmmoType type)
        {
            switch (type)
            {
                case AmmoType.Missile:
                    return 1;

                case AmmoType.Bomb:
                    return 5;

                case AmmoType.Minion:
                    return 15;
            }
            return 0;
        }
        #endregion
    }
}
