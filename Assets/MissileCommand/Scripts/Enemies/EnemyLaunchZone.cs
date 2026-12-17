using UnityEngine;

namespace BP.MissileCommand
{
    public class EnemyLaunchZone
    {
        public bool IsReady { get; private set; } = false;
        private float minX, maxX, spawnY, gameAreaZPosition;

        public void Initialise(
            EnemyLaunchZoneSettings newSettings)
        {
            gameAreaZPosition = newSettings.GameAreaZPosition;
            DefineLaunchArea(
                newSettings.SideMargin,
                newSettings.VerticalOffset,
                gameAreaZPosition
                );
        }

        public Vector3 GetLaunchpointAboveTarget(Vector3 targetPos)
        {
            return new Vector3(targetPos.x, spawnY, gameAreaZPosition);
        }

        public Vector3 GetRandomSpawnLocation()
        {
            float randomX = Random.Range(minX, maxX);

            return new Vector3(randomX, spawnY, gameAreaZPosition);
        }

        public void DefineLaunchArea(
            float sideMargin,
            float verticalOffset,
            float zPos
            )
        {
            Camera cam = Camera.main;

            // 1. Distance from the camera to your 2.5D gameplay plane (assuming gameplay is at Z = 0)
            float distanceToPlayfield = Mathf.Abs(cam.transform.position.z - zPos);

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
