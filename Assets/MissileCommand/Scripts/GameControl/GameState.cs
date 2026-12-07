using System;

namespace BP.MissileCommand
{
    [Flags]
    public enum GameState
    {
        None = 0,
        Initialising = 1,
        Menu = 2,
        Loading = 4,
        Gameplay = 8
    }
}
