using UnityEngine;

namespace BP.MissileCommand
{
    public class EnemyOrdnanceRegistrar : MonoBehaviour, IEnemyOrdnance, IRepackable, IAmmoDataConsumer
    {
        public GameObject GameObject => gameObject;
        public float HitRadius { get; private set; }
        private bool isLiveAmmo = false;

        public void SetAmmoData(ProjectileData newData)
        {
            HitRadius = newData.HitRadius;
        }

        public HitSphere Sphere => new HitSphere(transform.position, HitRadius);

        public void RegisterOrdnance()
        {
            LiveEnemyOrdnanceRegister.TrackOrdnance(this);
            isLiveAmmo = true;
        }

        public void RemoveOrdnance()
        {
            LiveEnemyOrdnanceRegister.RemoveOrdnance(this);
            isLiveAmmo = false;
        }

        public void Repack()
        {
            if(isLiveAmmo) RemoveOrdnance();
        }
    }
}
