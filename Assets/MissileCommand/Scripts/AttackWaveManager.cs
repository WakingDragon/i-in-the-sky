using UnityEngine;

namespace BP.MissileCommand
{
    public class AttackWaveManager
    {
        public bool IsReady { get; private set; } = false;
        private AttackWaves attackWaves;
        private EnemyLaunchAreaDefiner launchAreaDefiner;
        private BaseTargetsSet targetsSet;

        public void Setup(
            AttackWaves attackWaves, 
            EnemyLaunchAreaDefiner launchAreaDefiner, 
            BaseTargetsSet targetsSet)
        {
            this.attackWaves = attackWaves;
            this.launchAreaDefiner = launchAreaDefiner;
            this.targetsSet = targetsSet;

            SetupStatics(attackWaves);

            IsReady = true;
        }

        private void SetupStatics(AttackWaves attackWaves)
        {
            OrdnanceInPlay.SetMaxOrdnanceInPlay(attackWaves.maxOrdnanceInPlay);
        }

        public void Tick()
        {
            TestSpawn();
        }

        private void TestSpawn()
        {
            if(!OrdnanceInPlay.CanFire())
                return;
            OrdnanceInPlay.IncrementOrdnanceInPlay();

            var spawn = launchAreaDefiner.GetRandomSpawnLocation();
            var target = targetsSet.GetRandomTarget();
            var projectile = attackWaves.projectileData.CreateProjectile(spawn, Quaternion.identity);
            projectile.TargetPos = target.Position;
            projectile.ChangeState(MissileState.OnFlight);
            //projectile.FireAt(target.Position);

            

        }
    }
}
