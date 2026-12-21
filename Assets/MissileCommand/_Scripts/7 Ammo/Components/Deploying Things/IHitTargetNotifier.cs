using System;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IHitTargetNotifier
    {
        event Action<Vector3> HitPosition;
    }
}
