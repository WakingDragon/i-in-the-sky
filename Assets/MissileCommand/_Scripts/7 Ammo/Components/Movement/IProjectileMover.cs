using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IProjectileMover
    {
        float Altitude { get; }
        void SetFlightContext(FlightContext ctx);
        //void SetTargetAndSpeed(HitSphere atLaunch, HitSphere target, float speed);
        void StartMoving();
    }
}
