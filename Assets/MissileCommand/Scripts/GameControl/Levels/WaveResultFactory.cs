using DG.Tweening.Core.Easing;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class WaveResultFactory
    {
        public static WaveResult CreateWaveResult(
            WaveData wave,
            BaseManager baseManager
            )
        {
            WaveResult result = new WaveResult();

            //wave data
            result.WaveIndex = wave.WaveIndex;

            //bases remaining
            baseManager.CalculateRemainingLifePods(result);

            //score, infection, ammo
            GameStats.UpdateWaveResult(result);

            return result;
        }

    }
}
