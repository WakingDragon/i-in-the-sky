using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "MasterAsset", menuName = "BP/MissileCommand/MasterAsset")]
    public class MasterAsset : ScriptableObject
    {
        [Header("Environment")]
        public GameObject EnvironmentPrefab;

        [field: Header("Base Settings")]
        [field: SerializeField]
        public BaseManager BaseManagerPrefab;

        [field: SerializeField]
        public BaseUnit PodPrefab;

        [field: SerializeField]
        public Vector3[] PodLocations = new Vector3[]
        {
            new Vector3(-26.7f, 0f, 0.1f),
            new Vector3(27.7f, 0f, 0.9f),
            new Vector3(-7.1f, 0f, -5.1f)
        };

        [field: SerializeField]
        public BaseUnit TowerPrefab;

        [field: SerializeField]
        public Vector3[] TowerLocations = new Vector3[]
        {
            new Vector3(0.2f, 0f, 4.5f)
        };


        [field: Header("Enemy Settings")]
        [field: SerializeField]
        public Enemy EnemyPrefab;

        [field: SerializeField]
        public float TickInterval = 2f; //padding for the launch area on the left and right sides of the screen

        [field: Header("Game-wide Launch Area Settings")]
        [field:SerializeField]
        public float SideMargin = 5f; //padding for the launch area on the left and right sides of the screen

        [field: SerializeField]
        public float VerticalOffset = 0f; //vertical offset from the top of the screen to define the launch area

        [field: SerializeField]
        public float GameAreaZPosition = 0f;   //positin of the centre of the game area in the Z axis

        [field: Header("Bases")]
        [field: SerializeField]
        public BaseTargetsRegister BasesRegister { get; private set; }

        [field:Header("Levels")]
        [field: SerializeField]
        public Levels LevelsList { get; private set; }
    }
}
