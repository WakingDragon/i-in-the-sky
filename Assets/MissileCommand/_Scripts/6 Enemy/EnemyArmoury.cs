using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// TODO armoury should supply the weapon with speed, hitspheres, and everything set up already
    /// </summary>
    public class EnemyArmoury
    {
        private AmmoStore ammoStore;
        private ProjectileLauncher launcher;

        public void Initialise(AmmoStore newAmmoStore)
        {
            ammoStore = newAmmoStore;
            launcher = new ProjectileLauncher();
        }

        public void ExecuteSalvoPlan(SalvoPlan plan)
        {
            var ammos = plan.SalvoAmmo;

            foreach(var ammo in ammos)
            {
                //fetch the correct data from the AmmoStore
                ammo.SetData(ammoStore.GetAmmoData(ammo.Type));

                //launch
                Launch(ammo);
            }

        }

        private void Launch(ISalvoAmmo ammo)
        {
            if(ammo is MissileCard)
            {
                var p = (MissileCard)ammo;

                var projectile = launcher.Launch(
                    p.Launchpos,
                    p.Target.TargetSphere,
                    p.Data,
                    p.Speed,
                    p.Target);

                return;
            }

            if (ammo is BombCard)
            {
                var p = (BombCard)ammo;

                var projectile = launcher.Launch(
                    p.Launchpos,
                    p.Target.TargetSphere,
                    p.Data,
                    p.Speed,
                    p.Target);

                return;
            }

            if (ammo is SplitCard)
            {
                var p = (SplitCard)ammo;

                var projectile = launcher.Launch(
                    p.Launchpos,
                    p.Target.TargetSphere,
                    p.Data,
                    p.Speed,
                    p.Target);
                projectile.InjectAmmoCard(ammo);

                return;
            }

            Debug.Log($"ammo type not implemented:{ammo.Type}");
        }

    }
}
