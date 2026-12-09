using UnityEngine;
using Sirenix.OdinInspector;
using Unity.VisualScripting;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "LevelsList", menuName = "BP/MissileCommand/Levels List")]
    public class Levels : ScriptableObject
    {
        [Header("Levels (AttackWaves)")]
        [SerializeField]
        private AttackWaves[] waves;

        [TableList(AlwaysExpanded =true, ShowIndexLabels = true)]
        [Header("Waves")]
        [SerializeField]
        private WaveData[] newWaves;

        [Header("Auto Waves")]
        [SerializeField]
        private AutoWave auto;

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

        public AttackWaves GetWave(int index)
        {
            if(index < waves.Length && index > -1 && waves[index] != null)
            {
                return waves[index];
            }

            Debug.LogError($"No attack wave corresponding to index {index}");
            return null;
        }

        public WaveData GetNextWave(int index) //index starts at 0
        {
            if(index < newWaves.Length)
            {
                return newWaves[index];
            }
            else
            {
                return auto.GetAutoWave(index);
            }
        }
    }
}

