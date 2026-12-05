using System;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IProjectileDataProvider
    {
        //ITarget TargetInstance { get; }
        //Vector3 Target { get; }
        ProjectileData Data { get; }

        event Action<ProjectileData> OnDataProvided;

    }
}
