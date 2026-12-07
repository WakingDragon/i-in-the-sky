using UnityEngine;

namespace BP.MissileCommand
{ 
    public readonly struct TerminationContext
    {
        public readonly Vector3 ProjectilePosition;
        public readonly HitSphere TargetSphere;
        public readonly ITarget LiveTarget;
        public readonly Dmg Damage;

        public TerminationContext(
            Vector3 projectilePosition,
            HitSphere targetSphere,
            ITarget liveTarget,
            Dmg dmg
            )
        {
            ProjectilePosition = projectilePosition;
            TargetSphere = targetSphere;
            LiveTarget = liveTarget;
            Damage = dmg;
        }

    }
}
