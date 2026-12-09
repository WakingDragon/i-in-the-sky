using UnityEngine;

namespace BP.MissileCommand
{
    public class AttackController
    {
        public bool IsReady { get; private set; } = false;
        private AttackWaves wave;
        private EnemyLaunchZone zone;
        private BaseTargetsRegister targets;
        private ProjectileLauncher launcher;
        private Armoury armoury;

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
            armoury.PrepareWave(wave);

            LiveEnemyOrdnanceRegister.InitialiseOrdnanceInPlay(wave.MaxOrdnanceInPlay);

            IsReady = true;
        }

        public void Tick()
        {
            if (!IsReady) return;
            Attack();
        }

        private void Attack()
        {
            //is firing possible?
            if(!LiveEnemyOrdnanceRegister.CanFire(out int headroom))
                return;

            //available ammo
            int available = Mathf.Min(
                headroom,
                armoury.RemainingAmmo
            );

            //determine ammo type and salvo size
            var ctx = armoury.SelectAmmo(available);


            //is there a valid target?
            var target = targets.GetRandomTarget();
            if (target == null) return;


            var launchpoint = zone.GetRandomSpawnLocation();
            
            var projectile = launcher.Launch(
                launchpoint, 
                target.TargetSphere, 
                wave.ProjectileData, 
                target);

            //tell armoury to decrement that ammo type from stocks

        }
    }
}
