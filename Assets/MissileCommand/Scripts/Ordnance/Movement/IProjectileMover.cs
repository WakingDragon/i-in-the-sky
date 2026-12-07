using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IProjectileMover
    {
        void SetFlightContext(FlightContext ctx);
        //void SetTargetAndSpeed(HitSphere atLaunch, HitSphere target, float speed);
        void StartMoving();
    }
}
