using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class EnemyLaunchZoneSettings
    {
        [field: SerializeField]
        public float MissileSideMargin = 3f; //padding for the missile launch area on the left and right sides of the screen

        [field: SerializeField]
        public float OffScreenSpawnDistance = 0f; //offset from the screen where enemies will spawn

        [field: SerializeField]
        public float GameAreaZPosition = 0f;   //positin of the centre of the game area in the Z axis

        [field: SerializeField]
        public float ActionDistanceFromTop = 35f;   //the lowest Y point from the top where missiles might split or minions might fly 
    }
}
