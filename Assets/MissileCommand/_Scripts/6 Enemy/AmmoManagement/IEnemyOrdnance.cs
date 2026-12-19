using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IEnemyOrdnance
    {
        HitSphere Sphere { get; }
        GameObject GameObject { get; }
    }
}
