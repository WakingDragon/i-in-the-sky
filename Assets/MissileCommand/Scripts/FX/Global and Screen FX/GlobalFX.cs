using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Global and easily callable static class that different screen effect component can register with
    /// </summary>
    public static class GlobalFX
    {
        #region shake
        public static ScreenShake ScreenShake { get; private set; }
        public static void Shake(ScreenShakeSettings settings)
        {
            Shake(
                settings.Strength,
                settings.Duration,
                settings.Vibrato
                );
        }

        public static void Shake(
            float strength,
            float duration,
            int vibrato)
        {

            if (ScreenShake == null) return;

            ScreenShake.Shake(
                strength,
                duration,
                vibrato
                );
        }

        public static void ClearShake() => ScreenShake?.Clear();
        public static void SetScreenShaker(ScreenShake shaker) => ScreenShake = shaker;
        #endregion
    }
}
