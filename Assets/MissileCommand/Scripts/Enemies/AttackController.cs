using UnityEngine;

namespace BP.MissileCommand
{
    public class AttackController
    {
        public bool IsReady { get; private set; } = false;
        private bool isOuttaAmmo = false;
        private AttackWaves wave;
        private EnemyLaunchZone zone;
        private BaseTargetsRegister targets;
        private ProjectileLauncher launcher;
        private Armoury armoury;

        //timing
        private float salvoInterval = 5f;
        private float salvoCountdown = 1f;

        public void Initialise(
            EnemyLaunchZone launchZone)
        {
            zone = launchZone;
            launcher = new ProjectileLauncher();
            armoury = new Armoury();
        }

        public void PrepareWave(
            AttackWaves newWave, 
            BaseTargetsRegister newTargets)
        {
            wave = newWave;            
            targets = newTargets;
            salvoInterval = wave.SalvoInterval;
            armoury.PrepareWave(wave);

            LiveEnemyOrdnanceRegister.InitialiseOrdnanceInPlay(wave.MaxOrdnanceInPlay);

            isOuttaAmmo = false;

            IsReady = true;
        }

        public void Tick(float dt)
        {
            if (!IsReady) return;

            salvoCountdown -= dt;

            if (salvoCountdown <= 0f)
            {
                Attack();
                salvoCountdown = salvoInterval * Random.Range(0.75f,1.25f);
            }            
        }

        private void Attack()
        {
            //is firing possible?
            if (isOuttaAmmo) return;
            if(!LiveEnemyOrdnanceRegister.CanFire(out int headroom))
                return;

            //determine ammo type and salvo size
            var ctx = armoury.SelectAmmo(headroom);

            //loop through and find targets and launchpoints
            for (int i = 0; i < ctx.SalvoSize; i++)
            {
                //is there a valid target?
                var target = targets.GetRandomTarget();
                if (target == null) continue;

                //get launchpoint
                Vector3 launchpoint;
                if(ctx.Type == AmmoType.Bomb)
                {
                    launchpoint = zone.GetLaunchpointAboveTarget(target.TargetSphere.Position);
                }
                else
                {
                    launchpoint = zone.GetRandomSpawnLocation();
                }

                //launch
                var projectile = launcher.Launch(
                    launchpoint,
                    target.TargetSphere,
                    wave.ProjectileData,
                    target);

                //decrement armoury stocks
                armoury.AmmoUsed(ctx.Type, 1);
            }

            //check wave completion state
            CheckAmmoStocks();
        }

        private void CheckAmmoStocks()
        {
            isOuttaAmmo = (armoury.RemainingAmmo <= 0);
            if (isOuttaAmmo) Debug.Log($"Enemy out of ammo. Wave completed! Notify game that wave is complete.");
        }
    }
}
