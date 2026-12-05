using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseTowerWeapon : MonoBehaviour
    {
        public bool IsActive = true;
        public int AmmoCount = 5;

        [field: SerializeField]
        private ProjectileData ammoType;

        [field: SerializeField]
        private Transform launchTransform;

        private ProjectileLauncher launcher;

        private void Awake()
        {
            launcher = new ProjectileLauncher();
        }

        private void OnEnable()
        {
            MissileCommandPlayer.FireCommand += TryFire;
        }

        private void OnDisable()
        {
            MissileCommandPlayer.FireCommand -= TryFire;
        }

        private void TryFire(Vector3 target)
        {
            if (!HasAmmo()) return;
            launcher.Launch(
                launchTransform.position, 
                new HitSphere(target,0f), 
                ammoType);
            AdjustAmmo(-1);
        }
        public bool HasAmmo()
        {
            return (AmmoCount > 0 && ammoType != null);
        }

        private void AdjustAmmo(int change)
        {
            AmmoCount += change;
        }
    }
}
