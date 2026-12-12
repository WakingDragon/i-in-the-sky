using UnityEngine;

namespace BP.MissileCommand
{
    public class BaseTowerWeapon : MonoBehaviour
    {
        public bool IsActive = true;

        [field: SerializeField]
        private ProjectileData ammoType;

        [field: SerializeField]
        private Transform launchTransform;

        private ProjectileLauncher launcher;
        private PlayerArmoury armoury;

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

            launcher.Launch(
                launchTransform.position, 
                new HitSphere(target,0f), 
                ammoType,
                ammoType.Speed);

            armoury.DecrementAmmo(1);
        }
    }
}
