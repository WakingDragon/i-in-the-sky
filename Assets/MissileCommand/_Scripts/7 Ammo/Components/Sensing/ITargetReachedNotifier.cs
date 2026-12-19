using System;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface ITargetReachedNotifier
    {
        event Action TargetReached;

        void CheckDistance(HitSphere target, HitSphere obj, float buffer = 0f);
    }
}
