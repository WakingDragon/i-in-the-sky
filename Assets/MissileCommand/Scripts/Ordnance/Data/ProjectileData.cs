using UnityEngine;
using BP.Core.Foundation.Pooling;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "ProjectileData", menuName = "BP/MissileCommand/ProjectileData")]
    public class ProjectileData : ScriptableObject
    {
        [field: SerializeField]
        public GameObject prefab { get; private set; }

        [field: SerializeField]
        public Dmg Damage { get; private set; }

        [field: SerializeField]
        public float speed { get; private set; } = 10f;

        [field: SerializeField]
        public float HitRadius { get; private set; } = 2f;


        //little factory
        public Projectile CreateProjectile(Vector3 position, Quaternion rotation)
        {
            var thing = Pooler.Acquire<Projectile>(prefab, position, rotation, null);
            thing.SetData(this);
            return thing;
        }
    }
}
