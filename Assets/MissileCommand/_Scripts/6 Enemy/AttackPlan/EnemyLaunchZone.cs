using UnityEngine;

namespace BP.MissileCommand
{
    public class EnemyLaunchZone
    {
        public bool IsReady { get; private set; } = false;
        private float minX, maxX, gameAreaZPosition;
        public float SpawnY { get; private set; }
        private float topOfScreen;
        private Vector2 minMaxScreenXPos;
        private float actionDistanceFromTop; //total area where minions/splitters could spawn - fixed
        private Vector2 minMaxMinionSpawnHeight; //min varies per wave, max does not
        private Vector2 minMaxSplitHeight; //min varies per wave, max does not

        #region init
        public void Initialise(
            EnemyLaunchZoneSettings newSettings)
        {
            gameAreaZPosition = newSettings.GameAreaZPosition;
            DefineLaunchArea(
                newSettings.MissileSideMargin,
                newSettings.OffScreenSpawnDistance,
                gameAreaZPosition,
                newSettings.ActionDistanceFromTop
                );
        }

        public void DefineLaunchArea(
            float sideMargin,
            float verticalOffset,
            float zPos,
            float actionDistance
            )
        {
            Camera cam = Camera.main;

            // 1. Distance from the camera to your 2.5D gameplay plane (assuming gameplay is at Z = 0)
            float distanceToPlayfield = Mathf.Abs(cam.transform.position.z - zPos);

            // 2. Get world bounds at the top corners of the viewport
            Vector3 topLeft = cam.ViewportToWorldPoint(new Vector3(0f, 1f, distanceToPlayfield));
            Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1f, 1f, distanceToPlayfield));

            // 3. sideMargin (shrinks X range) and verticalOffset (shifts Y above screen)
            minMaxScreenXPos = new Vector2(topLeft.x, topRight.x);
            minX = topLeft.x + sideMargin;
            maxX = topRight.x - sideMargin;
            topOfScreen = topLeft.y;
            SpawnY = topOfScreen + verticalOffset;
            actionDistanceFromTop = actionDistance;

            //calc min/max spawn/split heights
            minMaxMinionSpawnHeight = new Vector2(
                topOfScreen - actionDistanceFromTop,
                topOfScreen - 1f
                );

            //MSDebug.Log($"minMaxMinionSpawnHeight:" + minMaxMinionSpawnHeight);

            minMaxSplitHeight = new Vector2(
                topOfScreen - actionDistanceFromTop,
                topOfScreen - 1f
                );

            IsReady = true;
        }
        #endregion

        #region wave
        public void PrepareWave(float proportionOfScreen)
        {
            //calc min/max spawn/split heights
            minMaxMinionSpawnHeight = new Vector2(
                topOfScreen - actionDistanceFromTop * proportionOfScreen,
                topOfScreen - 1f
                );

            minMaxSplitHeight = new Vector2(
                topOfScreen - actionDistanceFromTop * proportionOfScreen,
                topOfScreen - 1f
                );
        }
        #endregion

        public Vector3 GetBombLaunchpointAboveTarget(Vector3 targetPos)
        {
            return new Vector3(targetPos.x, SpawnY, gameAreaZPosition);
        }

        public HitSphere GetRandomMissileLaunchSphere(float radius)
        {
            return new HitSphere(
                GetRandomMissileSpawnLocation(),
                radius
                );
        }

        public Vector3 GetRandomMissileSpawnLocation()
        {
            float randomX = Random.Range(minX, maxX);

            return new Vector3(randomX, SpawnY, gameAreaZPosition);
        }

        public float GetRandomMissileSplitAltitude()
        {
            return Random.Range(minMaxSplitHeight.x, minMaxSplitHeight.y);
        }

        

        public AmmoFlightPath GetMinionFlightPath(float radius)
        {
            //choose left or right with random 01
            var sideRoll = Random.Range(0f, 1f);
            var startRoll = Random.Range(minMaxMinionSpawnHeight.x, minMaxMinionSpawnHeight.y);
            var endRoll = Random.Range(minMaxMinionSpawnHeight.x, minMaxMinionSpawnHeight.y);

            var leftX = minMaxScreenXPos.x - 2f;
            var rightX = minMaxScreenXPos.y + 2f;

            var left = new HitSphere(new Vector3(leftX, startRoll, gameAreaZPosition), radius);
            var right = new HitSphere(new Vector3(rightX, endRoll, gameAreaZPosition), radius);

            var t = new AmmoFlightPath();
            t.Distance = Vector3.Distance(left.Position, right.Position); //direction not important


            if (sideRoll < 0.5f)
            {
                t.Start = left;
                t.Target = right;

            }
            else
            {
                t.Start = right;
                t.Target = left;
            }

            return t;

        }

    }
}
