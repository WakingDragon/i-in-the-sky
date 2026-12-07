using UnityEngine;

namespace BP.MissileCommand
{ 
    public struct FlightContext
    {
        public HitSphere TargetSphere;
        public HitSphere OrdnanceSphere; //stores launchpoint to start
        public float Speed;
        public float Buffer;

        public FlightContext(
            HitSphere targetSphere,
            HitSphere ordnanceSphere,
            float speed,
            float buffer
            )
        {
            TargetSphere = targetSphere;
            OrdnanceSphere = ordnanceSphere;
            Speed = speed;
            Buffer = buffer;
        }
    }
}
