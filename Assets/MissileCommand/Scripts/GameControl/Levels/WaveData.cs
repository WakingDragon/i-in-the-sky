using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class WaveData
    {
        //player
        public int PlayerAmmo;

        //general enemy
        public int MaxLiveOrdnance = 5;
        public float SalvoInterval = 5f;

        //missiles
        public GameObject MissilePrefab;
        public int MissileCount = 10;
        public float MissileSpeed = 5f;
        public float MissileSplitChance = 0f;
        public int MaxMissileSalvo = 3;

        //bombs
        public GameObject BombPrefab;
        public int BombCount = 0;
        public float BombSpeed = 5f;
        public int MaxBombSalvo = 1;

        //minions
        public GameObject MinionPrefab;
        public int MinionCount = 0;
        public float MinionSpeed = 5f;
        public int MaxMinionLaunchAttempts = 1;

        public void InjectData(WaveData w) //copies the injected values to this
        {
            PlayerAmmo = w.PlayerAmmo;
            
            MaxLiveOrdnance = w.MaxLiveOrdnance;
            SalvoInterval = w.SalvoInterval;
            
            MissilePrefab = w.MissilePrefab;
            MissileCount = w.MissileCount;
            MissileSpeed = w.MissileSpeed;
            MissileSplitChance = w.MissileSplitChance;
            MaxMissileSalvo = w.MaxMissileSalvo;

            BombPrefab = w.BombPrefab;
            BombCount = w.BombCount;
            BombSpeed = w.BombSpeed;
            MaxBombSalvo = w.MaxBombSalvo;

            MinionPrefab = w.MinionPrefab;
            MinionCount = w.MinionCount;
            MinionSpeed = w.MinionSpeed;
            MaxMinionLaunchAttempts = w.MaxMinionLaunchAttempts;
        }
    }
}
