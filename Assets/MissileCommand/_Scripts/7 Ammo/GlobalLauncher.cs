using Unity.VisualScripting;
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
        private static ProjectileLauncher launcher;
        private static BaseTargetsRegister baseTargets;
        private static AmmoStore store;
        private static AttackController enemyAttackController;

        public static bool IsInitialised { get; private set; }

        #region lifecycle
        public static void Initialise(
            BaseTargetsRegister register,
            AmmoStore ammoStore)
        {
            launcher = new ProjectileLauncher();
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
            launcher = null;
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

            MSDebug.LogWarning($"enemy attack controller not assigned to global launcher");
        }
        #endregion

        #region firing
        public static void LaunchSalvo(SalvoPlan salvo, bool findBasetargets = false)
        {
            foreach(var item in salvo.SalvoAmmo)
            {
                if (findBasetargets)
                {
                    var t = baseTargets.GetRandomTarget();
                    item.SetITarget(t);
                }
                ExecuteLaunchByType(item);
            }
        }

        public static void ExecuteLaunchByType(ISalvoAmmo ammo)
        {
            MSDebug.LogConsole($"trying to launch:{ammo.Type}");
            if(ammo is MissileCard)
            {
                if (launcher == null) launcher = new ProjectileLauncher();

                var m = (MissileCard)ammo;
                launcher.Launch(
                    m.Launchpos,
                    m.Target.TargetSphere,
                    store.GetAmmoData(m.Type),
                    m.Speed,
                    m.Target
                    );
            }

            if(ammo is MinionCard)
            {
                var m = (MinionCard)ammo;
                LaunchMinion(m);
            }
        }

        public static void LaunchMinion(MinionCard minion)
        {
            MSDebug.LogWarning($"no implemented minion launch");
            
            var projectile = minion.Data.CreateProjectile(
                minion.Launchpos, 
                Quaternion.identity);

            var ctx = new FlightContext(
                new HitSphere(minion.Destination,minion.Data.HitRadius),
                new HitSphere(minion.Launchpos, minion.Data.HitRadius),
                minion.Speed,
                0f
                );
            projectile.InjectAmmoCard(minion);

            projectile.PrepareForFlight(ctx);

            projectile.Launch();
        }
        #endregion


    }
}
