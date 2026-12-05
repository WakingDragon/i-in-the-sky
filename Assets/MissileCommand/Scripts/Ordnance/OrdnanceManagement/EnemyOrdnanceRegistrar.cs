using UnityEngine;

namespace BP.MissileCommand
{
    public class EnemyOrdnanceRegistrar : MonoBehaviour, IEnemyOrdnance, IRepackable
    {
        private ILaunchNotifier launchNotifier;
        private IProjectileDataProvider dataProvider;
        public GameObject GameObject => gameObject;
        public float HitRadius { get; private set; }

        private void Awake()
        {
            launchNotifier = GetComponent<ILaunchNotifier>();
            if (launchNotifier != null)
                launchNotifier.Launched += RegisterOrdnance;

            dataProvider = GetComponent<IProjectileDataProvider>();
            if (dataProvider != null)
                dataProvider.OnDataProvided += UpdateFromData;
        }

        private void UpdateFromData(ProjectileData data)
        {
            HitRadius = data.HitRadius;
        }

        public HitSphere Sphere => new HitSphere(transform.position, HitRadius);

        private void RegisterOrdnance()
        {
            LiveEnemyOrdnanceRegister.TrackOrdnance(this);
        }

        public void Repack()
        {
            LiveEnemyOrdnanceRegister.RemoveOrdnance(this);
        }
    }
}
