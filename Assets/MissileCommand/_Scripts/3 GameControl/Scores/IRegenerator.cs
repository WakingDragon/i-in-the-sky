using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public interface IRegenerator
    {
        bool IsRegenerating { get; }
        float RegenPerSec { get; }

        Vector3 Position { get; }
    }

    public interface IRegenBonusProvider
    {
        float Bonus { get; }
        EcoItemBonusCondition BonusCondition { get; }
    }
}

