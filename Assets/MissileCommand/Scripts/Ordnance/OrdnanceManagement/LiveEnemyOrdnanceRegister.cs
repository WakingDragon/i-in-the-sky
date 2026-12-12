using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    public static class LiveEnemyOrdnanceRegister
    {
        private static int maxOrdnanceInPlay = 10;

        public static List<IEnemyOrdnance> currentOrdnance { get; private set; }

        public static int Count => currentOrdnance.Count;

        public static void InitialiseOrdnanceInPlay(int max)
        {
            maxOrdnanceInPlay = max;
            currentOrdnance = new List<IEnemyOrdnance>();
        }

        public static bool CanFire(out int headroom)
        {
            headroom = maxOrdnanceInPlay - currentOrdnance.Count;
            return headroom > 0;
        }

        public static void TrackOrdnance(IEnemyOrdnance thing)
        {
            if(!currentOrdnance.Contains(thing))
            {
                currentOrdnance.Add(thing);
            }
        }

        public static void RemoveOrdnance(IEnemyOrdnance thing)
        {
            if (currentOrdnance.Contains(thing))
            {
                currentOrdnance.Remove(thing);
                return;
            }
            Debug.Log("ordnance not found!");
        }
    }
}
