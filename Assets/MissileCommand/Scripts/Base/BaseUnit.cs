using BP.Core.Foundation.Pooling;
using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseUnit : MonoBehaviour, ITarget
    {
        [field:SerializeField]
        public BaseType baseType { get; private set; }

        //ITarget
        [field: SerializeField]
        public HitSphere TargetSphere { get; private set; }
        public GameObject GameObject => gameObject;
        public event Action TargetDestroyed;

        [SerializeField]
        private BaseTargetsRegister baseRegister;

        private IBaseHealthNotifier healthStateNotifier;

        private void Awake()
        {
            healthStateNotifier = GetComponent<IBaseHealthNotifier>();
            healthStateNotifier.HealthChanged += OnEnterHealthState;
        }

        public void Initialise(BaseManager manager, BaseTargetsRegister register)
        {
            baseRegister = register;

            TargetSphere = new HitSphere(transform.position, TargetSphere.HitRadius);

            if (baseRegister == null) Debug.LogError($"No {nameof(baseRegister)} on {gameObject.name}");
        }

        public void Activate()
        {
            baseRegister.AddTarget(this);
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
