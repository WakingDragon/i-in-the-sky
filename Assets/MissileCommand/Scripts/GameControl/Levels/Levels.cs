using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "LevelsList", menuName = "BP/MissileCommand/Levels List")]
    public class Levels : ScriptableObject
    {
        [Header("Levels (AttackWaves)")]
        [SerializeField]
        private AttackWaves[] waves;

        public AttackWaves GetWave(int index)
        {
            if(index < waves.Length && index > -1 && waves[index] != null)
            {
                return waves[index];
            }

            Debug.LogError($"No attack wave corresponding to index {index}");
            return null;
        }
    }
}

