using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class EnemyLaunchZoneSettings
    {
        [field: SerializeField]
        public float SideMargin = 5f; //padding for the launch area on the left and right sides of the screen

        [field: SerializeField]
        public float VerticalOffset = 0f; //vertical offset from the top of the screen to define the launch area

        [field: SerializeField]
        public float GameAreaZPosition = 0f;   //positin of the centre of the game area in the Z axis
    }
}
