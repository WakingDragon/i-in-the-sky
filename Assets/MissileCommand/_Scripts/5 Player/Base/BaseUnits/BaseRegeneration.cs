using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// This refers to its role in regenerating the planet, not a service provided to regenerate the pod.
    /// </summary>
    public class BaseRegeneration : MonoBehaviour, IBaseSnapshotConsumer, IRegenerator
    {
        private BaseUnitSnapshot snapshot;
        private IBaseHealthNotifier healthNotifier;

        public bool IsRegenerating => snapshot.IsRegenerating;
        public float RegenPerSec => snapshot.RegenPerSec;
        public Vector3 Position => transform.position;

        #region lifecycle
        private void Awake()
        {
            healthNotifier = GetComponent<IBaseHealthNotifier>();
            if (healthNotifier != null)
                healthNotifier.OnHealthChanged += HealthChanged;
        }

        public void SetBaseUnitSnapshot(BaseUnitSnapshot snapshot)
        {
            this.snapshot = snapshot;

            if(snapshot.IsRegenerating) GameStats.Regen.RegisterRegenerator(this);
        }
        #endregion

        private void HealthChanged(BaseHealthState state)
        {
            if(!snapshot.IsRegenerating) GameStats.Regen.UnregisterRegenerator(this);
        }

        
    }
}
