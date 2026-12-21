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

        public void ExecuteSalvoPlan(SalvoPlan salvo)
        {
            var salvoAmmo = salvo.SalvoAmmo;
            //string s = "salvo: ";

            foreach(var ammo in salvoAmmo)
            {
                //s = s + "/" + ammo.Type.ToString(); 
                //fetch the correct data from the AmmoStore
                ammo.SetData(ammoStore.GetAmmoData(ammo.Type));

                //launch
                Launch(ammo);
            }
            //Debug.Log(s);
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

            if (ammo is MinionCard)
            {
                var p = (MinionCard)ammo;

                //GlobalLauncher.

                //var projectile = launcher.Launch(
                //    p.Launchpos,
                //    p.Target.TargetSphere,
                //    p.Data,
                //    p.Speed,
                //    p.Target);
                //projectile.InjectAmmoCard(ammo);

                return;
            }

            Debug.Log($"ammo type not implemented:{ammo.Type}");
        }

    }
}
