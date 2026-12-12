using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public interface ITarget
    {
        HitSphere TargetSphere { get; }
        GameObject GameObject { get; }
        event Action TargetDestroyed;
    }
}
