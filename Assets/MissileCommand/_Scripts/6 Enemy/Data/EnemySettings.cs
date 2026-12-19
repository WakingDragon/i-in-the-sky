using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class EnemySettings
    {
        [field: SerializeField]
        public Enemy EnemyPrefab { get; private set; }

        [field: SerializeField]
        public float TickInterval { get; private set; } = 0.5f; 
    }
}
