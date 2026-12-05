using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IProjectileMover
    {
        void SetTargetAndSpeed(HitSphere atLaunch, HitSphere target, float speed);
        void StartMoving();
    }
}
