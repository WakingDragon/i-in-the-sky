using UnityEngine;

namespace BP.MissileCommand
{
    public class EnemyLaunchAreaDefiner : MonoBehaviour
    {
        private Camera cam;
        public bool IsReady { get; private set; } = false;

        [SerializeField]
        private float sideMargin = 5f; //padding for the launch area on the left and right sides of the screen

        [SerializeField]
        private float verticalOffset = 0f; //vertical offset from the top of the screen to define the launch area

        [SerializeField]
        private float gameAreaZPosition = 0f;   //positin of the centre of the game area in the Z axis

        private float minX, maxX, spawnY;

        public Vector3 GetRandomSpawnLocation()
        {
            float randomX = Random.Range(minX, maxX);

            return new Vector3(randomX, spawnY, gameAreaZPosition);
        }

        public void DefineLaunchArea()
        {
            cam = Camera.main;

            // 1. Distance from the camera to your 2.5D gameplay plane (assuming gameplay is at Z = 0)
            float distanceToPlayfield = Mathf.Abs(cam.transform.position.z - gameAreaZPosition);

            // 2. Get world bounds at the top corners of the viewport
            Vector3 topLeft = cam.ViewportToWorldPoint(new Vector3(0f, 1f, distanceToPlayfield));
            Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1f, 1f, distanceToPlayfield));

            // 3. sideMargin (shrinks X range) and verticalOffset (shifts Y above screen)
            minX = topLeft.x + sideMargin;
            maxX = topRight.x - sideMargin;
            spawnY = topLeft.y + verticalOffset;

            IsReady = true;
        }
    }
}
