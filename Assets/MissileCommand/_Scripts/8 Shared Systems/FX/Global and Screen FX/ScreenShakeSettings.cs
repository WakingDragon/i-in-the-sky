using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public struct ScreenShakeSettings
    {
        [Min(0)] public float Strength;
        [Min(0)] public float Duration;
        [Min(1)] public int Vibrato;
    }
}
