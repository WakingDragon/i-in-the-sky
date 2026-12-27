
using UnityEngine;

namespace BP.MissileCommand
{
    public class ShieldFX : MonoBehaviour, IBaseSnapshotConsumer
    {
        [SerializeField] private Material fullShieldMat;
        [SerializeField] private Material damagedShieldMat;
        [SerializeField] private Renderer shieldRenderer;
        [SerializeField] private ParticleSystem debrisParticles;

        private BaseUnitSnapshot snapshot;

        private IBaseHealthNotifier healthNotifier;

        public void SetBaseUnitSnapshot(BaseUnitSnapshot snapshot)
        {
            if (this.snapshot != null) this.snapshot.OnShieldChanged -= SetShieldVisual;

            this.snapshot = snapshot;
            var shield = snapshot.Shield;
            SetShieldVisual(shield);
            this.snapshot.OnShieldChanged += SetShieldVisual;
            //MSDebug.LogConsole($"base:{snapshot.Shield}");
        }

        private void Awake()
        {
            healthNotifier = GetComponent<IBaseHealthNotifier>();
            if (healthNotifier != null)
                healthNotifier.OnHealthChanged += OnHealthChanged;
        }

        private void OnHealthChanged(BaseHealthState state)
        {
            var shield = snapshot.Shield;
            SetShieldVisual(shield);

            var health = snapshot.Health;
            Debris(shield, health);
        }

        private void SetShieldVisual(float shield)
        {
            if(shield > 110f)
            {
                shieldRenderer.sharedMaterial = fullShieldMat;
                shieldRenderer.gameObject.SetActive(true);
            }
            else if(shield > 0f)
            {
                shieldRenderer.sharedMaterial = damagedShieldMat;
                shieldRenderer.gameObject.SetActive(true);
            }
            else
            {
                shieldRenderer.sharedMaterial = fullShieldMat;
                shieldRenderer.gameObject.SetActive(false);
            }
        }

        private void Debris(float shield, float health)
        {
            if (shield > 0f) return;

            debrisParticles.Emit(20);
        }
    }
}
