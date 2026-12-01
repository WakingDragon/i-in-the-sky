using UnityEngine;

namespace BP.MissileCommand
{
    public static class OrdnanceInPlay
    {
        private static int maxOrdnanceInPlay = 10;
        private static int currentOrdnanceInPlay = 0;

        public static void SetMaxOrdnanceInPlay(int max)
        {
            maxOrdnanceInPlay = max;
            currentOrdnanceInPlay = 0;
        }

        public static bool CanFire()
        {
            Debug.Log($"Ordnance in play: {currentOrdnanceInPlay}/{maxOrdnanceInPlay}");
            return (currentOrdnanceInPlay < maxOrdnanceInPlay) && (currentOrdnanceInPlay >= 0);
        }

        public static void IncrementOrdnanceInPlay()
        {
            currentOrdnanceInPlay++;
        }

        public static void DecrementOrdnanceInPlay()
        {
            currentOrdnanceInPlay--;
        }
    }
}
