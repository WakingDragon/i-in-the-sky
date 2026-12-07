using System;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface ITargetDataProvider
    {
        ITarget TargetInstance { get; }
        HitSphere TargetSphere { get; }
    }
}
