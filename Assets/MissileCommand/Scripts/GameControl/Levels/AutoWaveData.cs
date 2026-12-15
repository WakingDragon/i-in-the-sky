using UnityEngine;
using System;

namespace BP.MissileCommand
{
    public class AutoWaveData
    {
        public int WaveIndex;
        public float TestFloat; // only debug
        public int TestInt; // only debug

        //missiles
        public int MissileCount = 12;
        public float MissileSpeed = 5;
        public float MissileSplitProbability = 0.1f;
        public int MissileScore = 80;
        public int MissilePurge = 1;

        //bombs
        public int BombCount = 1;
        public float BaseBombSpeed = 10f;
        public float BombSpeedVariance = 0f;
        public int BombScore = 80;
        public int BombPurge = 1;

        //minions
        public int MinionCount = 0;
        public float MaxMinionDepth = 0f;
        public float MinionSpeed = 5;
        public int MinionMaxSalvos = 2;
        public int MinionScore = 1;
        public int MinionPurge = 1;

        //player ammo
        public int PlayerAmmo = 10;
        public float PlayerAmmoSpeed = 20f;

        //enemy ammo mgmt
        public int MaxLiveOrdnance = 5;
        public float SalvoInterval = 1f;
        public int MaxSalvoSize = 4;


        //survival bonuses
        public int BaseUnitBonus = 100;
        public int AmmoUnitBonus = 1;


        public override string ToString()
        {
            return $"Wave{WaveIndex}/Lvl{WaveIndex+1}:Ammo mod={TestInt},SalvoInterval={SalvoInterval}";
        }
    }

    

}

