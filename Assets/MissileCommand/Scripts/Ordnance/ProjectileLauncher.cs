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
            if(target == null)
            {
                projectile.PrepareForLaunch(
                    launchPoint, 
                    targetSphere);
            }
            else
            {
                projectile.PrepareForLaunch(launchPoint, target);
            }
            projectile.Launch();
            return projectile;
        }
    }
}
