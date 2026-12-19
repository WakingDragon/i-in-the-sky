using UnityEngine;
using Sirenix.OdinInspector;
using Unity.VisualScripting;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "LevelsData", menuName = "BP/MissileCommand/Levels Data")]
    public class Levels : ScriptableObject
    {
        [Header("Wave Generation")]
        [field:SerializeField] 
        public WaveDataFactory AutoWaveGenerator { get; private set; }

        [field: SerializeField]
        public AmmoStore AmmoStore { get; private set; }
    }
}

