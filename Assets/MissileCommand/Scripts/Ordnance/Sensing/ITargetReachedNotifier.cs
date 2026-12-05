using System;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface ITargetReachedNotifier
    {
        event Action TargetReached;
        void SetProfile(float sensitivity, float radius);

        void CheckDistance(HitSphere target, HitSphere obj);

        //void CheckDistance(Vector3 target, Vector3 pos);
    }
}
