using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace BP.MissileCommand
{
    public class SplitCard : ISalvoAmmo
    {
        //public Vector3 Launchpos { get; private set; }
        public HitSphere LaunchSphere { get; private set; }
        public HitSphere TargetSphere { get; private set; }
        public float DeployAltitude = 0f;
        public float DeployTime = 0f;
        public float Speed { get; set; }
        public int PayloadCount; //always standard missiles
        public List<MissileCard> Payload;

        public void SetLaunchSphere(HitSphere sphere) => LaunchSphere = sphere;

        //ISalvoAmmo
        public AmmoType Type { get; } = AmmoType.SplitMissile;
        public ProjectileData Data { get; private set; }
        public void SetData(ProjectileData data) { Data = data; }
        //public void SetLaunchpos(Vector3 pos) => Launchpos = pos;
        public ITarget Target { get; private set; }
        public bool RequiresITarget => true;
        public void SetITarget(ITarget target)
        {
            Target = target;

            //calc the deployment time from launch
            if (Target != null)
            {
                TargetSphere = target.TargetSphere;

                DeployTime = CalculateVerticalDeploymentTime(
                    Target.TargetSphere.Position,
                    LaunchSphere.Position,
                    DeployAltitude,
                    Speed);
            }
        }

        private float CalculateVerticalDeploymentTime(
            Vector3 targetPos, 
            Vector3 startPos,
            float deployY,
            float speed)
        {
            //distance
            Vector3 toTarget = targetPos - startPos;
            float distance = toTarget.magnitude;
            if (distance <= 0f || speed <= 0f) return 0f;

            //vertical speed
            Vector3 direction = toTarget / distance;
            float verticalSpeed = direction.y * speed;
            if (Mathf.Abs(verticalSpeed) < 0.0001f) return 0f;

            //deploy time after launch
            return (deployY - startPos.y) / verticalSpeed;
        }

        public override string ToString()
        {
            //return "SPLIT ///deployAlt:" + DeployAltitude +
            //    ",speed:" + Speed +
            //    ",payload.count:" + Payload.Count +
            //    ",launchpos:" + Launchpos;
            return $"SPLIT ({Payload.Count})";
        }
    }
}
