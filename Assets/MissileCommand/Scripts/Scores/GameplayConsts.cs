using UnityEngine;

namespace BP.MissileCommand
{
    public static class GameplayConsts
    {
        public const int AMMO_BONUS = 100;
        public const int POD_BONUS = 1000;
        public const int NEW_POD_COST = 50000;

        public static int MaxPodCount { get; private set; } = 4;
        public static void SetMaxPodCount(int count) => MaxPodCount = count;

        public static int CalculateAmmoBonus(int multiplier, int ammoLeft)
        {
            var bonus = multiplier * AMMO_BONUS * ammoLeft;
            if (bonus < 0) bonus = 0;
            return bonus;
        }

        public static int CalculateLifePodBonus(int multiplier, int basesLeft)
        {
            var bonus = multiplier * POD_BONUS * basesLeft;
            if (bonus < 0) bonus = 0;
            return bonus;
        }
    }
    
}
