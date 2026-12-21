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
        public ProjectileData SplitData { get; private set; }

        [field: SerializeField]
        public ProjectileData BombData { get; private set; }

        [field: SerializeField]
        public ProjectileData MinionData
        { get; private set; }

        public ProjectileData GetAmmoData(AmmoType type)
        {
            switch (type)
            {
                case AmmoType.Missile:
                    return MissileData;

                case AmmoType.SplitMissile:
                    return SplitData;

                case AmmoType.Bomb:
                    return BombData;

                case AmmoType.Minion:
                    return MinionData;

                default:
                    return null;
            }
        }
    }
}
