using UnityEngine;

namespace BP.MissileCommand
{
    [System.Serializable]
    public class AutoWave
    {
        //baseline
        private int baseIndex;
        private WaveData baseWave;

        [Header("Per-Wave Increments")]
        public int PlayerAmmoMod = 0;
        public int MissilesCountMod = 1;
        public float MissileSpeedMod = 0.25f;
        public int MaxOrdnanceMod = 1;

        public void SetBaselineWave(int index, WaveData data)
        {
            baseIndex = index;
            baseWave = new WaveData();
            baseWave.InjectData(data);
        }

        public WaveData GetAutoWave(int newIndex)
        {
            var wave = new WaveData();
            wave.InjectData(baseWave);
            wave.SetIndex(newIndex);
            var multiplier = newIndex - baseIndex;

            wave.PlayerAmmoMod = PlayerAmmoMod;
            wave.MissileCount += MissilesCountMod * multiplier;
            wave.MissileSpeed += MissileSpeedMod * multiplier;
            wave.MaxLiveOrdnance += MaxOrdnanceMod * multiplier;

            return wave;
        }
    }
}
