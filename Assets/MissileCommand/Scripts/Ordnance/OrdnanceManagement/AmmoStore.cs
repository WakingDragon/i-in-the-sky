using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Stored and set in the levels asset
    /// Just a factory for supplying item datas
    /// </summary>
    [System.Serializable]
    public class AmmoStore
    {
        [field:Header("Enemy ammo prefabs")]
        [field:SerializeField]
        public ProjectileData MissileData { get; private set; }

        [field: SerializeField]
        public ProjectileData BombData { get; private set; }

        public ProjectileData GetAmmoPrefab(AmmoType type, WaveData data)
        {
            switch (type)
            {
                case AmmoType.Missile:
                    return MissileData;

                case AmmoType.Bomb:
                    return BombData;

                default:
                    return null;
            }
        }
    }
}
