using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BombCard : ISalvoAmmo
    {
        public float Speed { get; set; }
        public float SpawnY;
        //public Vector3 Launchpos { get; private set; }

        //ISalvoAmmo
        public AmmoType Type { get; } = AmmoType.Bomb;
        public ProjectileData Data { get; private set; }
        //public void SetLaunchpos(Vector3 pos) => Launchpos = pos;
        public void SetData(ProjectileData data) { Data = data; }
        public ITarget Target { get; private set; }

        public bool RequiresITarget => true;

        public HitSphere LaunchSphere { get; private set; }
        public HitSphere TargetSphere { get; private set; }

        public void SetITarget(ITarget target)
        {
            Target = target;
            TargetSphere = target.TargetSphere;

            var targetPos = target.TargetSphere.Position;
            LaunchSphere = new HitSphere(
                new Vector3(targetPos.x,SpawnY,targetPos.z),
                Data.HitRadius);
        }

        public void SetLaunchSphere(HitSphere sphere) => LaunchSphere = sphere;


        public override string ToString()
        {
            return "BOMB";
        }

        
    }
}
