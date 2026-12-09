using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "AttackWave_new", menuName = "BP/MissileCommand/Level (AttackWave)")]
    public class AttackWaves : ScriptableObject
    {
        [field:SerializeField]
        public GameObject Environment { get; private set; }

        [field:Header("Missiles")]
        [field: SerializeField]
        public ProjectileData ProjectileData { get; private set; }

        [field: SerializeField]
        public int MissileCount { get; private set; } = 12;

        [field: SerializeField]
        public float MissileSpeed { get; private set; } = 5;

        [field: SerializeField]
        public float ChanceOfMissileSplit { get; private set; } = 0f;

        [field: SerializeField]
        public int MaxMissilesPerSalvo { get; private set; } = 3;


        [field: Header("SmartBombs")]
        [field: SerializeField]
        public ProjectileData BombData { get; private set; }

        [field: SerializeField]
        public int BombCount { get; private set; } = 0;

        [field: SerializeField]
        public float BombSpeed { get; private set; } = 5;

        [field: SerializeField]
        public float ChanceOfBombSplit { get; private set; } = 0f;

        [field: SerializeField]
        public int MaxBombsPerSalvo { get; private set; } = 1;


        [field: Header("General Enemy Stats")]
        [field: SerializeField]
        public int MaxOrdnanceInPlay { get; private set; } = 5;

        [field: SerializeField]
        public float SalvoInterval { get; private set; } = 5f;


    }
}
