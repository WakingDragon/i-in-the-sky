using System;

namespace BP.MissileCommand
{
    public static class HUDStats
    {
        public static int Score { get; private set; } = 0;
        public static event Action<int> OnScoreChanged;

        public static int Ammo { get; private set; } = 0;
        public static event Action<int> OnAmmoChanged;

        public static float Infection { get; private set; } = 100f;
        public static event Action<float> OnInfectionChanged;

        public static void ChangeScore(int change)
        {
            Score += change;
            OnScoreChanged?.Invoke(Score);
        }

        public static void ChangeAmmo(int change)
        {
            Ammo += change;
            OnAmmoChanged?.Invoke(Ammo);
        }

        public static void ChangeInfection(int change)
        {
            Infection += change;
            OnInfectionChanged?.Invoke(Infection);
        }

        public static void ResetStats()
        {
            Score = 0;
            Ammo = 0;
            Infection = 100f;
        }
    }
}
