using UnityEngine;

namespace BP.MissileCommand
{
    public class AttackController
    {
        public bool IsReady { get; private set; } = false;
        private bool isOuttaAmmo = false;
        private WaveData waveData;
        private EnemyLaunchZone zone;
        private BaseTargetsRegister targets;
        private ProjectileLauncher launcher;
        private EnemyArmoury armoury;
        private AttackPlanGenerator planner;

        //timing
        private float salvoInterval = 5f;
        private float salvoCountdown = 1f;

        public void Initialise(
            EnemyLaunchZone launchZone,
            AmmoStore newAmmoStore)
        {
            zone = launchZone;
            launcher = new ProjectileLauncher();
            armoury = new EnemyArmoury();
            armoury.Initialise(newAmmoStore);
            planner = new AttackPlanGenerator();
            //planner.Initialise(launchZone);
        }

        public void PrepareWave(
            WaveData newData, 
            BaseTargetsRegister newTargets)
        {
            waveData = newData;            
            targets = newTargets;
            salvoInterval = waveData.SalvoInterval;
            armoury.PrepareWave(waveData);

            LiveEnemyOrdnanceRegister.InitialiseOrdnanceInPlay(waveData.MaxLiveOrdnance);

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
            //is the wave finished
            CheckIfWaveCompleted();
            if (isOuttaAmmo) return;

            //is firing possible?
            if (!LiveEnemyOrdnanceRegister.CanFire(out int headroom))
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
                switch(ctx.Type)
                {
                    case AmmoType.Bomb:
                        launchpoint = zone.GetBombLaunchpointAboveTarget(target.TargetSphere.Position);
                        break;

                    case AmmoType.SplitMissile:
                        launchpoint = zone.GetRandomMissileSpawnLocation();
                        Debug.Log($"Set split altitude here");
                        break;

                    default: //includes missiles
                        launchpoint = zone.GetRandomMissileSpawnLocation();
                        break;

                }

                //launch
                var projectile = launcher.Launch(
                    launchpoint,
                    target.TargetSphere,
                    ctx.Data,
                    waveData.MissileSpeed,
                    target);

                //decrement armoury stocks
                armoury.AmmoUsed(ctx.Type, 1);
            }

            //check wave completion state
            CheckAmmoStocks();
        }

        private void CheckIfWaveCompleted()
        {
            if (isOuttaAmmo && LiveEnemyOrdnanceRegister.Count == 0)
            {
                App.Game.OnWaveCompleted();
            }
        }

        private void CheckAmmoStocks()
        {
            isOuttaAmmo = (armoury.RemainingAmmo <= 0);
        }
    }
}
