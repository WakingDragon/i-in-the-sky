using System;
using System.Collections;
using System.Threading;
using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseTowerWeapon : MonoBehaviour, IFireNotifier
    {
        public bool IsActive = true;

        [field: SerializeField]
        private ProjectileData ammoType;

        [field: SerializeField]
        private float aimSpeed = 180f;

        [SerializeField] private Transform gunPivot;
        [SerializeField] private Transform launchpoint;

        private ProjectileLauncher launcher;
        private PlayerArmoury armoury;

        //aiming and firing stuff
        private bool isAiming = false;
        private Vector3 pendingTarget;
        private Quaternion targetRotation;
        public event Action OnFire;

        #region lifecycle
        private void Awake()
        {
            armoury = GameStats.PlayerAmmo;
            launcher = new ProjectileLauncher();
            PlayerInputRouter.FireCommand += TryFire;
        }

        private void OnDestroy()
        {
            PlayerInputRouter.FireCommand -= TryFire;
        }
        #endregion

        private void TryFire(Vector3 target)
        {
            if (!armoury.HasAmmo) return;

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
            armoury.DecrementAmmo(1);
            OnFire?.Invoke();
        }
    }
}
