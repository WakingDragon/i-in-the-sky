using UnityEngine;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    public class AttackController
    {
        public bool IsReady { get; private set; } = false;

        //planning
        private WaveData waveData;
        private EnemyLaunchZone zone;
        private AttackPlanGenerator planner;
        private Queue<SalvoPlan> plan;
        private AmmoStore store;

        //implmentation
        private BaseTargetsRegister targets;

        //timing
        private float salvoInterval = 5f;
        private float salvoCountdown = 1f;

        #region lifecycle
        public void Initialise(
            EnemyLaunchZone launchZone,
            AmmoStore newAmmoStore)
        {
            store = newAmmoStore;
            zone = launchZone;
            planner = new AttackPlanGenerator();

            GlobalLauncher.InjectEnemyAttackController(this);
        }
        #endregion

        #region attack plan mgmt
        public void PrepareWave(
            WaveData newData, 
            BaseTargetsRegister newTargets)
        {
            waveData = newData;            
            targets = newTargets;
            salvoInterval = waveData.SalvoInterval;

            var planAsList = planner.GenerateAttackPlan(store, zone, waveData);
            plan = new Queue<SalvoPlan>(planAsList);

            LiveEnemyOrdnanceRegister.InitialiseOrdnanceInPlay(waveData.MaxLiveOrdnance);

            IsReady = true;
        }

        public void AddSalvoToQueue(SalvoPlan salvo, bool requireNewLaunchpos = false)
        {
            if (plan == null || salvo == null)
            {
                MSDebug.LogWarning($"Salvo or Salvo Plan does not exist! Attempt to add salvo failed");
                return;
            }

            if (requireNewLaunchpos)
            {
                var salvoAmmo = salvo.SalvoAmmo;
                foreach (var ammo in salvoAmmo)
                {
                    ammo.SetLaunchSphere(zone.GetRandomMissileLaunchSphere(ammo.Data.HitRadius));
                    //ammo.SetLaunchpos(zone.GetRandomMissileSpawnLocation());
                }
            }

            plan.Enqueue(salvo);
            //MSDebug.LogConsole($"Salvo Returned:{salvo.ToString()}");
        }
        #endregion

        #region attacks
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

            //is firing possible?
            if (!LiveEnemyOrdnanceRegister.CanFire(out int headroom))
                return;

            //2nd check there are still things in the queue
            if (plan.Count == 0) return;

            //check if next salvo meets headroom
            var nextSalvoSize = plan.Peek().SalvoSize;
            if (nextSalvoSize > headroom) return;
            var salvoPlan = plan.Dequeue();


            GlobalLauncher.LaunchEnemySalvo(salvoPlan);

            //assign targets
            //var ammos = salvoPlan.SalvoAmmo;
            //bool abandon = false;
            //foreach (var ammo in ammos)
            //{
            //    if(ammo.RequiresITarget) //only the minion doesn't
            //    {
            //        var t = targets.GetRandomTarget();
            //        if (t == null)
            //        {
            //            App.Game.GameOverLostCheck(out bool hasLost);
            //            abandon = hasLost;
            //        }
            //        else
            //        {
            //            ammo.SetITarget(t);
            //        }
            //    }
            //}

            ////if(!abandon) armoury.ExecuteSalvoPlan(salvoPlan);

            return;

        }

        

        private void CheckIfWaveCompleted()
        {
            if (LiveEnemyOrdnanceRegister.Count == 0 && plan.Count == 0)
            {
                GameControl.Instance.GameOverLostCheck(out bool hasLost);
                if(!hasLost) GameControl.Instance.OnWaveCompleted();
            }
        }
        #endregion
    }
}
