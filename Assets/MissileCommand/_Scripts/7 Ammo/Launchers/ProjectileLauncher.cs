using UnityEngine;

namespace BP.MissileCommand
{
    public class ProjectileLauncher
    {

        public Projectile Launch(
            Vector3 launchPoint, 
            HitSphere targetSphere, 
            ProjectileData projectileData,
            float speed,
            ITarget target = null)
        {
            var projectile = projectileData.CreateProjectile(launchPoint, Quaternion.identity);

            var ctx = new FlightContext(
                target?.TargetSphere ?? targetSphere,
                new HitSphere(launchPoint, projectileData.HitRadius),
                speed,
                0f
                );

            projectile.PrepareForFlight(ctx, target);

            projectile.Launch();
            return projectile;
        }        
    }
}
