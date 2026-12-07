using BP.Core.Foundation.Pooling;
using System;
using System.Collections;
using UnityEngine;

namespace BP.MissileCommand
{
    public class Projectile : MonoBehaviour, IProjectileDataProvider, ILaunchNotifier, IHitTargetNotifier
    {
        public ProjectileData Data { get; private set; }
        
        public ProjectileState State = ProjectileState.Packed;

        //components
        private IProjectileMover mover;
        private ITargetReachedNotifier targetReachedNotifier;
        private IDestroyedNotifier destroyedNotifier;
        private IDetonator detonator;
        private EnemyOrdnanceRegistrar registrar;

        private ITerminationEffect[] terminationEffects;

        //helpers
        public FlightControl Flight { get; private set; }
        private Repacker repacker;

        //IProjectileDataProvider
        public event Action<ProjectileData> OnDataProvided;

        //Lifecycle events: ILaunchNotifier, IHitTargetNotifier
        public event Action Launched;
        public event Action<Vector3> HitPosition;


        #region initialisation
        private void Awake()
        {
            Flight = GetComponent<FlightControl>();
            mover = GetComponent<IProjectileMover>();
            detonator = GetComponent<IDetonator>();
            registrar = GetComponent<EnemyOrdnanceRegistrar>();
            repacker = new Repacker(transform);

            terminationEffects = GetComponents<ITerminationEffect>();

            targetReachedNotifier = GetComponent<ITargetReachedNotifier>();
            if (targetReachedNotifier != null) targetReachedNotifier.TargetReached += TargetReached;

            destroyedNotifier = GetComponent<IDestroyedNotifier>();
            if (destroyedNotifier != null)
                destroyedNotifier.Destroyed += OnDestroyed;
        }

        public void SetData(ProjectileData data)
        {
            Data = data;
            OnDataProvided?.Invoke(Data);
        }
        #endregion

        #region state
        private void UpdateState(ProjectileState newState)
        {
            State = newState;
            switch (State)
            {
                case ProjectileState.Launched:
                    Launched?.Invoke();
                    break;

                case ProjectileState.HitTarget: //will both become Terminate
                    HitPosition?.Invoke(Flight.Ctx.TargetSphere.Position); //e.g. fx
                    break;

                case ProjectileState.Repacking:
                    Repack();
                    break;
            }
        }
        #endregion

        #region PrepareForFlight
        public void PrepareForFlight(
            Vector3 launchPoint, 
            HitSphere target, 
            ITarget instance = null)
        {
            UpdateState(ProjectileState.PrepareForLaunch);

            var ctx = Flight.FlightPlan(
                launchSphere: new HitSphere(launchPoint, Data.HitRadius),
                targetSphere: instance?.TargetSphere ?? target,
                speed: Data.speed,
                buffer: Consts.ENEMY_SENSITIVITY,
                targetInstance: instance
                );

            mover.SetFlightContext(ctx);
            if(registrar != null) registrar.RegisterOrdnance();
        }
        #endregion

        #region Launch
        public void Launch()
        {
            gameObject.SetActive(true);
            mover.StartMoving();
            UpdateState(ProjectileState.Launched);
            
        }
        #endregion

        #region Termination
        private void RunTerminationEffects(TerminationReason reason)
        {
            var ctx = new TerminationContext(
                transform.position,
                Flight.TargetSphere,
                Flight.TargetInstance,
                Data.Damage
                );

            foreach (var effect in terminationEffects)
            {
                if(effect.TriggerReason == reason)
                {
                    effect.Apply(ctx);
                }
            }
        }

        private void TargetReached()
        {
            detonator.Detonate(Data.Damage, Flight.Ctx.TargetSphere.Position, Flight.TargetInstance);
            UpdateState(ProjectileState.HitTarget);
            Repack();
        }

        private void OnDestroyed()
        {
            if (State == ProjectileState.Destroyed) return;

            UpdateState(ProjectileState.Destroyed);
            if (registrar != null) registrar.RemoveOrdnance();
            RunTerminationEffects(TerminationReason.Intercepted);

            Repack();
        }
        #endregion

        #region Repack and repool
        private void Repack()
        {
            repacker.Repack();
            State = ProjectileState.Packed;
        }
        #endregion

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(
                transform.position, 
                Data.HitRadius);
        }
    }
}
