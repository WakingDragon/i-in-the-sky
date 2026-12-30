using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "MasterAsset", menuName = "BP/MissileCommand/MasterAsset")]
    public class MasterAsset : ScriptableObject
    {
        [Header("Environment")]
        public GameObject EnvironmentPrefab;

        [field: Header("Player Settings")]
        [field: SerializeField]
        public BaseSettings BaseSettings { get; private set; }

        [field: SerializeField]
        public BaseTargetsRegister BasesRegister { get; private set; }

        [field: Header("Enemy Settings")]
        [field: SerializeField]
        public EnemySettings EnemySettings { get; private set; }

        [field:SerializeField]
        public EnemyLaunchZoneSettings LaunchZone { get; private set; }

        [field: SerializeField]
        public Levels LevelsList { get; private set; }

        [field: Header("Misc anim stuff")]
        [field: SerializeField]
        public Gradient RegenFloatTextGradient { get; private set; }
    }
}
