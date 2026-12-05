using System;

namespace BP.MissileCommand
{ 
    public interface ILaunchNotifier
    {
        event Action Launched;
    }
}
