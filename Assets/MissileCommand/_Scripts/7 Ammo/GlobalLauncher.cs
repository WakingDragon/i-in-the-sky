using Unity.VisualScripting;
using UnityEngine;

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

        private static void ExecuteLaunchByType(ISalvoAmmo ammo)
        {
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
            //get minion from pool
            //set the data including the card (need an interface for this?)
        }
        #endregion


    }
}
