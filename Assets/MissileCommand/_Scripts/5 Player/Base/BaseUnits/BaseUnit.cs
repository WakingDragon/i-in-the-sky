using BP.Core.Foundation.Pooling;
using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseUnit : MonoBehaviour, ITarget
    {
        //ITarget
        [field: SerializeField]
        public HitSphere TargetSphere { get; private set; }
        public GameObject GameObject => gameObject;
        public event Action TargetDestroyed;

        private BaseTargetsRegister baseRegister;
        public BaseUnitSnapshot Snapshot { get; private set; }
        private IBaseSnapshotConsumer[] snapshotConsumers;

        private IBaseHealthNotifier healthStateNotifier;
        public BaseHealthState HealthState => healthStateNotifier?.HealthState ?? BaseHealthState.Ruined;

        private void Awake()
        {
            healthStateNotifier = GetComponent<IBaseHealthNotifier>();
            healthStateNotifier.OnHealthChanged += OnEnterHealthState;

            snapshotConsumers = GetComponents<IBaseSnapshotConsumer>();
        }

        public void Initialise(
            BaseBuilder builder, 
            BaseTargetsRegister register,
            BaseUnitSnapshot snapshot)
        {
            baseRegister = register;

            Snapshot = snapshot;
            UpdateSnapshot(Snapshot);

            TargetSphere = new HitSphere(transform.position, TargetSphere.HitRadius);

            if (baseRegister == null) Debug.LogError($"No {nameof(baseRegister)} on {gameObject.name}");
        }

        public void Activate()
        {
            baseRegister.AddTarget(this);
            UpdateSnapshot(Snapshot);
        }

        public void UpdateSnapshot(BaseUnitSnapshot newSnapshot)
        {
            //it is a class so consumers should have a reference to it
            if(Snapshot != newSnapshot) Snapshot = newSnapshot;
            if (Snapshot.CurrentState() != BaseHealthState.Ruined) baseRegister.AddTarget(this);

            foreach(var consumer in snapshotConsumers)
            {
                if (consumer != null) consumer.SetBaseUnitSnapshot(Snapshot);
            }
        }

        #region healthState
        private void OnEnterHealthState(BaseHealthState state)
        {
            switch (state)
            {
                case BaseHealthState.Ruined:
                    BaseRuined();
                    break;
            }
        }

        private void BaseRuined()
        {
            TargetDestroyed?.Invoke();
            baseRegister.RemoveTarget(this);
        }
        #endregion

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(TargetSphere.Position, TargetSphere.HitRadius);
        }
    }
}
