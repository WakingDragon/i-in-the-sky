using BP.Core.Foundation.Pooling;
using System;
using System.Collections;
using UnityEngine;

namespace BP.MissileCommand
{
    public class Projectile : MonoBehaviour, ILaunchNotifier, IAmmoStateNotifier
    {
        public ProjectileData MissileData { get; private set; }
        
        public ProjectileState State = ProjectileState.Packed;

        //components
        private IProjectileMover mover;
        private ITargetReachedNotifier targetReachedNotifier;
        private IDestroyedNotifier destroyedNotifier;
        private EnemyOrdnanceRegistrar registrar;

        private ITerminationEffect[] terminationEffects;
        private IAmmoDataConsumer[] dataConsumers;
        private ISalvoCardConsumer[] salvoConsumers;
        
        

        //helpers
        public FlightControl Flight { get; private set; }
        private Repacker repacker;

        public event Action Launched;
        public event Action<ProjectileState> OnEnterAmmoState;


        #region initialisation
        private void Awake()
        {
            Flight = GetComponent<FlightControl>();
            mover = GetComponent<IProjectileMover>();
            registrar = GetComponent<EnemyOrdnanceRegistrar>();
            repacker = new Repacker(transform);

            terminationEffects = GetComponents<ITerminationEffect>();
            dataConsumers = GetComponents<IAmmoDataConsumer>();
            salvoConsumers = GetComponents<ISalvoCardConsumer>();

            targetReachedNotifier = GetComponent<ITargetReachedNotifier>();
            if (targetReachedNotifier != null) targetReachedNotifier.TargetReached += TargetReached;

            destroyedNotifier = GetComponent<IDestroyedNotifier>();
            if (destroyedNotifier != null)
                destroyedNotifier.Destroyed += OnDestroyed;
        }

        public void SetData(ProjectileData data)
        {
            MissileData = data;

            foreach(var c in dataConsumers)
            {
                c.SetAmmoData(data);
            }
        }

        public void InjectAmmoCard(ISalvoAmmo card)
        {
            foreach (var c in salvoConsumers)
            {
                c.InjectAmmoCard(card);
            }
        }
        #endregion

        #region state
        private void UpdateState(ProjectileState newState)
        {
            State = newState;
            OnEnterAmmoState?.Invoke(State);
            if (State == ProjectileState.Launched) Launched?.Invoke();
        }
        #endregion

        #region PrepareForFlight
        public void PrepareForFlight(
            FlightContext ctx, 
            ITarget instance = null)
        {
            UpdateState(ProjectileState.PrepareForLaunch);
            ctx.Buffer = 1f;
            Flight.FlightPlan(ctx, instance);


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
                MissileData,
                reason
                );

            foreach (var effect in terminationEffects)
            {
                if(effect.TriggerReason == reason)
                {
                    effect.ApplyTerminationEffect(ctx);
                }
            }
        }

        private void TargetReached()
        {
            UpdateState(ProjectileState.HitTarget);
            RunTerminationEffects(TerminationReason.TargetHit);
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
            UpdateState(ProjectileState.Packed);
        }
        #endregion

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(
                transform.position, 
                MissileData.HitRadius);
        }
    }
}
