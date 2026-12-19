using System;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IAmmoDataConsumer
    {
        void SetAmmoData(ProjectileData newData);

    }
}
