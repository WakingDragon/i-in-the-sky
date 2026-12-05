using System;
using UnityEngine;

namespace BP.MissileCommand
{ 
    public interface IDestroyedNotifier
    {
        event Action Destroyed;
    }
}
