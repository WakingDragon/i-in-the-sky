using UnityEngine;

namespace BP.MissileCommand
{
    public class MissileCard : ISalvoAmmo
    {
        //public Vector3 Launchpos { get; private set; }
        public HitSphere LaunchSphere { get; private set; }
        public HitSphere TargetSphere { get; private set; }
        public float Speed { get; set; }

        //ISalvoAmmo
        public AmmoType Type { get; } = AmmoType.Missile;
        public ProjectileData Data { get; private set; }
        public void SetData(ProjectileData data) { Data = data; }
        //public void SetLaunchpos(Vector3 pos) => Launchpos = pos;
        public void SetLaunchSphere(HitSphere sphere) => LaunchSphere = sphere;
        public ITarget Target { get; private set; }
        public bool RequiresITarget => true;
        public void SetITarget(ITarget target)
        {
            Target = target;
            TargetSphere = Target.TargetSphere;
        }

        public override string ToString()
        {
            //return "MISSILE ///speed:" + Speed +
            //    ",launchpos:" + Launchpos;
            return $"MISSILE";
        }
    }
}
