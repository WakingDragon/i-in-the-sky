using UnityEngine;

namespace BP.MissileCommand
{ 
    public readonly struct TerminationContext
    {
        public readonly Vector3 ProjectilePosition;
        public readonly HitSphere TargetSphere;
        public readonly ITarget LiveTarget;
        public readonly ProjectileData Data;
        public readonly TerminationReason Reason;

        public TerminationContext(
            Vector3 projectilePosition,
            HitSphere targetSphere,
            ITarget liveTarget,
            ProjectileData data,
            TerminationReason reason
            )
        {
            ProjectilePosition = projectilePosition;
            TargetSphere = targetSphere;
            LiveTarget = liveTarget;
            Data = data;
            Reason = reason;
        }

    }
}
