using System;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Simple bus that allows ammo events to be reported to a single space so we don't need to add new functions to every ammo type to handle stuff they don't care about (like scoring)
    /// Excludes things like: armoury stocks, key lifecycle components (like add/remove LiveOrdnanceRegister)
    /// </summary>
    public static class AmmoEventBus
    {
        public static event Action<TerminationContext> OnProjectileTerminated;

        public static void ReportProjectileTermination(TerminationContext ctx)
        {
            OnProjectileTerminated?.Invoke(ctx);
        }
    }
}
