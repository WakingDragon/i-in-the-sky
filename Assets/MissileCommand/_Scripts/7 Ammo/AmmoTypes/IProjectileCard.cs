using UnityEngine;

namespace BP.MissileCommand
{
    public interface IProjectileCard
    {
        ProjectileData Data { get; }
        HitSphere LaunchSphere { get; }
        HitSphere TargetSphere { get; }
        float Speed { get; }
        ITarget Target { get; }
    }
}
