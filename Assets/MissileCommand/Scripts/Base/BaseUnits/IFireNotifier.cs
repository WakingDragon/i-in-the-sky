using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public interface IFireNotifier
    {
        event Action OnFire;
    }
}

