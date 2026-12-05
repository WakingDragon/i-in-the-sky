using UnityEngine;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "AttackWaves", menuName = "BP/MissileCommand/AttackWaves")]
    public class AttackWaves : ScriptableObject
    {
        [field: SerializeField]
        public int maxOrdnanceInPlay { get; private set; } = 10;

        [field:SerializeField]
        public ProjectileData projectileData { get; private set; }
    }
}
