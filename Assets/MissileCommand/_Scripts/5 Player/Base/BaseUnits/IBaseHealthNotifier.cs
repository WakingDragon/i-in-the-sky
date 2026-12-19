using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public interface IBaseHealthNotifier
    {
        BaseHealthState HealthState { get; }
        event Action<BaseHealthState> OnHealthChanged;
    }
}
