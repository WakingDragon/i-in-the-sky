using UnityEngine;
using BP.Core.Foundation.Pooling;

namespace BP.MissileCommand
{
    [CreateAssetMenu(fileName = "ProjectileData", menuName = "BP/MissileCommand/ProjectileData")]
    public class ProjectileData : ObjectData
    {
        [field: SerializeField]
        public float speed { get; private set; } = 10f;


        //little factory
        public Projectile CreateProjectile(Vector3 position, Quaternion rotation)
        {
            var thing = GameObjectFactory.Acquire<Projectile>(this, position, rotation);
            thing.SetProjectileData(this);
            return thing;
        }
    }
}
