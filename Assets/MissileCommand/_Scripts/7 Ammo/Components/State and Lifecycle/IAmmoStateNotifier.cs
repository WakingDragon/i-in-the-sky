using System;

namespace BP.MissileCommand
{ 
    public interface IAmmoStateNotifier
    {
        event Action<ProjectileState> OnEnterAmmoState;
    }
}
