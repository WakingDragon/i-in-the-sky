using UnityEngine;

namespace BP.MissileCommand
{
    public class PlayerMissileCard : IProjectileCard
    {
        public ProjectileData Data { get; }
        public HitSphere LaunchSphere { get; }
        public HitSphere TargetSphere { get; }
        public float Speed => Data.Speed;
        public ITarget Target => null;

        public PlayerMissileCard(ProjectileData data, Vector3 muzzle, Vector3 aimPoint)
        {
            Data = data;
            LaunchSphere = new HitSphere(muzzle, data.HitRadius);
            TargetSphere = new HitSphere(aimPoint, 0f);
        }
    }
}
