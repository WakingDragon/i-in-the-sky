using System;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseTowerWeapon : MonoBehaviour, IFireNotifier, IBaseSnapshotConsumer
    {
        [field: SerializeField]
        private ProjectileData ammoType;

        [field: SerializeField]
        private float aimSpeed = 180f;

        [SerializeField] private Transform gunPivot;
        [SerializeField] private Transform launchpoint;

        private ProjectileLauncher launcher;
        private PlayerAmmoCount ammoCounter;

        //aiming and firing stuff
        private bool isAiming = false;
        private Vector3 pendingTarget;
        private Quaternion targetRotation;
        public event Action OnFire;

        //health
        private IBaseHealthNotifier health;
        private bool stillAlive = true;

        #region lifecycle
        private void Awake()
        {
            ammoCounter = GameStats.PlayerAmmo;
            launcher = new ProjectileLauncher();
            
            //init health-related status
            health = GetComponent<IBaseHealthNotifier>();
            health.OnHealthChanged += OnBaseHealthChanged;
        }

        private void OnEnable()
        {
            PlayerInputRouter.FireCommand += TryFire;
        }

        public void SetBaseUnitSnapshot(BaseUnitSnapshot snapshot)
        {
            OnBaseHealthChanged(snapshot.CurrentState());
        }

        private void OnDisable()
        {
            PlayerInputRouter.FireCommand -= TryFire;
        }

        private void OnDestroy()
        {
            if(health != null) health.OnHealthChanged -= OnBaseHealthChanged;    
        }
        #endregion

        #region health
        public void OnBaseHealthChanged(BaseHealthState state)
        {
            if(state == BaseHealthState.Ruined)
            {
                stillAlive = false;
            }
            else
            {
                stillAlive = true;
            }
        }
        #endregion

        #region firing
        private void TryFire(Vector3 target)
        {
            if (!ammoCounter.HasAmmo || !stillAlive) return;

            Vector3 direction = target - gunPivot.position;
            direction.z = 0f;

            if (direction.sqrMagnitude < 0.0001f) return;

            float angle = Vector3.SignedAngle(Vector3.up, direction, Vector3.forward);
            targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);

            pendingTarget = target;
            isAiming = true;
        }
        
        private void Update()
        {
            if (!isAiming) return;

            gunPivot.rotation = Quaternion.RotateTowards(
                gunPivot.rotation,
                targetRotation,
                aimSpeed * Time.deltaTime);

            if (Quaternion.Angle(gunPivot.rotation, targetRotation) < 0.1f)
            {
                gunPivot.rotation = targetRotation;
                
                Fire(pendingTarget);
            }
        }

        private void Fire(Vector3 target)
        {
            launcher.Launch(
                launchpoint.position,
                new HitSphere(target, 0f),
                ammoType,
                ammoType.Speed);

            isAiming = false;
            ammoCounter.DecrementAmmo(1);
            OnFire?.Invoke();
        }
        #endregion
    }
}
