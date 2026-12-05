using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    public static class LiveEnemyOrdnanceRegister
    {
        private static int maxOrdnanceInPlay = 10;

        public static List<IEnemyOrdnance> currentOrdnance { get; private set; }

        public static void InitialiseOrdnanceInPlay(int max)
        {
            maxOrdnanceInPlay = max;
            currentOrdnance = new List<IEnemyOrdnance>();
        }

        public static bool CanFire()
        {
            return (currentOrdnance.Count < maxOrdnanceInPlay);
        }

        public static void TrackOrdnance(IEnemyOrdnance thing)
        {
            if(!currentOrdnance.Contains(thing))
            {
                currentOrdnance.Add(thing);
            }
            //Debug.Log($"Ordnance count:{currentOrdnance.Count}");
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
