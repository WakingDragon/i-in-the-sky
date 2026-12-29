using System;

namespace BP.MissileCommand
{
    public interface IRegenerator
    {
        bool IsRegenerating { get; }
        float RegenPerSec { get; }
    }
}

