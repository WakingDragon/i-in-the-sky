using UnityEngine;

namespace BP.MissileCommand
{
    public class EnemyOrdnanceRegistrar : MonoBehaviour, IEnemyOrdnance, IRepackable
    {
        private IProjectileDataProvider dataProvider;
        public GameObject GameObject => gameObject;
        public float HitRadius { get; private set; }
        private bool isLiveAmmo = false;

        private void Awake()
        {
            dataProvider = GetComponent<IProjectileDataProvider>();
            if (dataProvider != null)
                dataProvider.OnDataProvided += UpdateFromData;
        }

        private void UpdateFromData(ProjectileData data)
        {
            HitRadius = data.HitRadius;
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
