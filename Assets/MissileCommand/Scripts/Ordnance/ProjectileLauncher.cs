using UnityEngine;

namespace BP.MissileCommand
{
    public class ProjectileLauncher
    {
        public Projectile Launch(
            Vector3 launchPoint, 
            HitSphere targetSphere, 
            ProjectileData projectileData,
            ITarget target = null)
        {
            var projectile = projectileData.CreateProjectile(launchPoint, Quaternion.identity);

            projectile.PrepareForFlight(
                launchPoint,
                target?.TargetSphere ?? targetSphere, 
                target
                );

            projectile.Launch();
            return projectile;
        }
    }
}
