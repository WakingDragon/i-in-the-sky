using UnityEngine;
using Sirenix.OdinInspector;
using Unity.VisualScripting;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "LevelsList", menuName = "BP/MissileCommand/Levels List")]
    public class Levels : ScriptableObject
    {
        [TableList(AlwaysExpanded =true, ShowIndexLabels = true)]
        [Header("Waves")]
        [SerializeField]
        private WaveData[] newWaves;

        [Header("Auto Waves")]
        [SerializeField]
        private AutoWave auto;

        [Header("new autowaves")]
        [field:SerializeField] 
        public AutoWaveDataParams AutoWaveGenerator { get; private set; }

        //init function checks there is at least 1 wave, then uses the last wave as the baseline for AutoWave
        public void Initialise()
        {
            if(newWaves.Length < 1)
            {
                Debug.LogError($"No waves in levels asset");
                return;
            }

            var baseIndex = newWaves.Length - 1;
            var baseWave = newWaves[baseIndex];

            auto.SetBaselineWave(baseIndex, baseWave);
        }

        public WaveData GetWave(int index) //index starts at 0
        {
            if(index < newWaves.Length)
            {
                newWaves[index].SetIndex(index);
                return newWaves[index];
            }
            else
            {
                return auto.GetAutoWave(index);
            }
        }
    }
}

