using UnityEngine;

namespace BP.MissileCommand
{
    //takes in 2 HitSpheres and optional 'buffer'
    //(positive buffer increases radius of collision trigger)
    public static class DistanceCheck
    {
        public static bool HasHitTarget(HitSphere obj, HitSphere target, float buffer = 0f)
        {
            var offset = target.Position - obj.Position;
            var hitDistance = target.HitRadius + obj.HitRadius + buffer;
            return offset.sqrMagnitude <= (hitDistance * hitDistance);
        }

        public static bool HasHitTarget(HitSphere obj, Vector3 target, float buffer = 0f)
        {
            var newTarget = new HitSphere()
            {
                Position = target,
                HitRadius = 0f
            };
            return HasHitTarget(obj, newTarget, buffer);
        }
    }
}
