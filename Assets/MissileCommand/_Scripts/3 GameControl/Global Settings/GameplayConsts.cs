using UnityEngine;

namespace BP.MissileCommand
{
    public static class GameplayConsts
    {
        public const int NEW_POD_COST = 50000;

        public static int MaxPodCount { get; private set; } = 4;
        public static void SetMaxPodCount(int count) => MaxPodCount = count;

    }
    
}
