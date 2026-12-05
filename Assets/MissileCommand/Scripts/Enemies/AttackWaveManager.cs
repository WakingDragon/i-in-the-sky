using UnityEngine;

namespace BP.MissileCommand
{
    public class AttackWaveManager
    {
        public bool IsReady { get; private set; } = false;
        private AttackWaves attackWaves;
        private EnemyLaunchAreaDefiner launchAreaDefiner;
        private BaseTargetsRegister targets;
        private ProjectileLauncher launcher;

        public void Setup(
            AttackWaves attackWaves, 
            EnemyLaunchAreaDefiner launchAreaDefiner,
            BaseTargetsRegister targetsSet)
        {
            this.attackWaves = attackWaves;
            this.launchAreaDefiner = launchAreaDefiner;
            this.targets = targetsSet;
            launcher = new ProjectileLauncher();

            SetupStatics(attackWaves);

            IsReady = true;
        }

        private void SetupStatics(AttackWaves attackWaves)
        {
            LiveEnemyOrdnanceRegister.InitialiseOrdnanceInPlay(attackWaves.maxOrdnanceInPlay);
        }

        public void Tick()
        {
            if (!IsReady) return;
            TestSpawn();
        }

        private void TestSpawn()
        {
            if(!LiveEnemyOrdnanceRegister.CanFire())
                return;

            var launchPoint = launchAreaDefiner.GetRandomSpawnLocation();
            var target = targets.GetRandomTarget();
            if (target == null) return;
            var projectile = launcher.Launch(
                launchPoint, 
                target.TargetSphere, 
                attackWaves.projectileData, 
                target);

        }
    }
}
