using UnityEngine;
using static UnityEngine.GraphicsBuffer;

namespace BP.MissileCommand
{
    /// <summary>
    /// Should take over from flak deployer and projectile launcher
    /// Handles all launching of shite
    /// </summary>
    public static class GlobalLauncher
    {
        private static BaseTargetsRegister baseTargets;
        private static AmmoStore store;
        private static AttackController enemyAttackController;

        public static bool IsInitialised { get; private set; }

        #region lifecycle
        public static void Initialise(
            BaseTargetsRegister register,
            AmmoStore ammoStore)
        {
            baseTargets = register;
            store = ammoStore;

            IsInitialised = true;
        }

        public static void InjectEnemyAttackController(AttackController controller)
        {
            enemyAttackController = controller;
        }

        public static void Shutdown()
        {
            enemyAttackController = null;
            store = null;
            baseTargets = null;

            IsInitialised = false;
        }
        #endregion

        #region salvo mgmt
        public static void ReturnSalvoToEnemyQueue(SalvoPlan salvo, bool requireNewLaunchpos = false)
        {
            if(enemyAttackController != null)
            {
                enemyAttackController.AddSalvoToQueue(salvo, requireNewLaunchpos);
                return;
            }
        }
        #endregion

        #region firing
        public static void LaunchEnemySalvo(SalvoPlan salvo)
        {
            //assign targets
            var ammos = salvo.SalvoAmmo;
            bool abandon = false;
            foreach (var ammo in ammos)
            {
                if (ammo.RequiresITarget) //only the minion doesn't
                {
                    var t = baseTargets.GetRandomTarget();
                    if (t == null)
                    {
                        GameControl.Instance.GameOverLostCheck(out bool hasLost);
                        abandon = hasLost;
                    }
                    else
                    {
                        ammo.SetITarget(t);
                    }
                }
                if (!abandon) Launch(ammo); //ExecuteLaunchByType(ammo);
            }            
        }

        public static Projectile Launch(IProjectileCard card)
        {
            var projectile = card.Data.CreateProjectile(
                card.LaunchSphere.Position, Quaternion.identity);

            var ctx = new FlightContext(
                card.TargetSphere, card.LaunchSphere, card.Speed, 0f);

            if (card is ISalvoAmmo ammo)
                projectile.InjectAmmoCard(ammo);

            projectile.PrepareForFlight(ctx, card.Target);
            projectile.Launch();
            return projectile;
        }
        #endregion
    }
}
