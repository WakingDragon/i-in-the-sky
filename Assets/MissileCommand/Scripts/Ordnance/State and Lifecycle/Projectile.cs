using BP.Core.Foundation.Pooling;
using System;
using System.Collections;
using UnityEngine;

namespace BP.MissileCommand
{
    public class Projectile : MonoBehaviour, IProjectileDataProvider, ILaunchNotifier, ITargetDataProvider, IHitTargetNotifier
    {
        public ProjectileData Data { get; private set; }
        public Vector3 Launchpoint { get; private set; }
        
        public ProjectileState State = ProjectileState.Packed;

        //components
        private IProjectileMover mover;
        private ITargetReachedNotifier targetReachedNotifier;
        private IDestroyedNotifier destroyedNotifier;
        private IDetonator detonator;

        //extras
        private Repacker repacker;

        //IProjectileDataProvider
        public event Action<ProjectileData> OnDataProvided;

        //Lifecycle events: ILaunchNotifier, IHitTargetNotifier
        public event Action Launched;
        public event Action<Vector3> HitPosition;

        //IHitRadiusProvider
        public float HitRadius => Data.HitRadius;


        //ITargetDataProvider
        public HitSphere Target { get; private set; }
        public ITarget TargetInstance { get; private set; } //optional reference to target

        #region initialisation
        private void Awake()
        {
            mover = GetComponent<IProjectileMover>();
            detonator = GetComponent<IDetonator>();
            repacker = new Repacker(transform);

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
                    Launched?.Invoke(); //e.g. ordnanceregistrar
                    break;

                case ProjectileState.HitTarget:
                    HitPosition?.Invoke(Target.Position); //e.g. fx
                    break;

                case ProjectileState.Repacking:
                    Repack();
                    break;
            }
        }
        #endregion

        #region PrepareForLaunch
        public void PrepareForLaunch(Vector3 launchPoint, ITarget instance)
        {
            TargetInstance = instance;
            TargetInstance.TargetDestroyed += RemoveTargetIfAlreadyDestroyed;
            PrepareForLaunch(launchPoint, TargetInstance.TargetSphere);
        }

        public void PrepareForLaunch(Vector3 launchPoint, HitSphere target)
        {
            UpdateState(ProjectileState.PrepareForLaunch);

            Launchpoint = launchPoint;
            Target = target;
            mover.SetTargetAndSpeed(
                new HitSphere(Launchpoint,Data.HitRadius), 
                Target, 
                Data.speed);

            if (targetReachedNotifier != null) 
                targetReachedNotifier.SetProfile(
                    Consts.ENEMY_SENSITIVITY, 
                    Consts.BASE_RADIUS);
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

        #region TargetHit and Destroyed - from events
        private void RemoveTargetIfAlreadyDestroyed()
        {
            if (TargetInstance == null) return;
            TargetInstance.TargetDestroyed -= RemoveTargetIfAlreadyDestroyed;
            TargetInstance = null;
        }

        private void TargetReached()
        {
            detonator.Detonate(Target.Position, TargetInstance);
            UpdateState(ProjectileState.HitTarget);
            Repack();
        }

        private void OnDestroyed()
        {
            UpdateState(ProjectileState.Destroyed);
            Repack();
        }
        #endregion

        #region Repack and repool
        private void Repack()
        {
            if(TargetInstance!= null) TargetInstance.TargetDestroyed -= RemoveTargetIfAlreadyDestroyed;
            TargetInstance = null;
            repacker.Repack();
            State = ProjectileState.Packed;
        }
        #endregion

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, HitRadius);
        }
    }
}
