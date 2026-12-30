using System.Collections.Generic;
using System;
using UnityEngine;
using BP.Juice;

namespace BP.MissileCommand
{
    /// <summary>
    /// holds list of IRegenerator: they register and unregister themselves
    /// checks list every tick (tick supplied by some go somwhere?)
    /// </summary>
    public class RegenManager
    {
        private float regenTarget = 1000f;
        private Gradient floatTextGradient;

        //tick
        private readonly float tickInterval = 5f; //interval redoing the calcs ~5f is right during gameplay
        private float tickTimer = 0f;

        //regenerators
        private List<IRegenerator> regenerators = new();
        private float totalRegenPerSec = 0f;
        public event Action<float> OnRegenPerSecChanged;

        //regen progress
        public float TotalRegen { get; private set; } = 0f;
        public float RegenProgress => TotalRegen / regenTarget;
        public bool RegenComplete => RegenProgress >= 1f;
        public event Action<float> OnRegenProgressChanged; //sends float


        //old stuff
        public int RareErfsCollected { get; private set; } = 0;
        public int RareErfsTarget { get; private set; } = 750;
        public float RareErfsProgress { get; private set; } = 0f;

        private WaveData wave;

        public event Action<float> OnPurgeChanged; //transmits the percentage of purge accomplished

        #region lifecycle
        public void Initialise(Gradient gradient)
        {
            AmmoEventBus.OnAmmoTerminated += OnProjectileIntercepted;
            tickTimer = tickInterval;
            floatTextGradient = gradient;
        }

        public void Shutdown()
        {
            AmmoEventBus.OnAmmoTerminated -= OnProjectileIntercepted;
        }
        #endregion

        #region wave/game/tick
        public void StartNewGame(WaveData data)
        {
            wave = data;
            tickTimer = tickInterval;
            TotalRegen = 0f;
            RareErfsCollected = 0;
            SetPurgeProgress(0);
        }

        public void StartNewWave(WaveData data)
        {
            wave = data;
            tickTimer = tickInterval;
        }

        public void Tick(float dt)
        {
            if(tickTimer > 0f)
            {
                tickTimer -= dt;
                return;
            }

            tickTimer = tickInterval;

            TickRegenerators();
            //var regenThisInterval = totalRegenPerSec * tickInterval;
            //ProcessRegenIncrement(regenThisInterval);            
        }
        #endregion

        #region regenerator mgmt
        public void RegisterRegenerator(IRegenerator r)
        {
            if (!regenerators.Contains(r)) regenerators.Add(r);
            CalculateTotalRegenPerSec();
        }

        public void UnregisterRegenerator(IRegenerator r)
        {
            if (regenerators.Contains(r)) regenerators.Remove(r);
            CalculateTotalRegenPerSec();
        }

        private void CalculateTotalRegenPerSec()
        {
            var oldR = totalRegenPerSec;
            float r = 0f;
            foreach(var regen in regenerators)
            {
                if (regen != null && regen.IsRegenerating) 
                    r += regen.RegenPerSec;
            }
            totalRegenPerSec = r;

            if (totalRegenPerSec != oldR)
            {
                OnRegenPerSecChanged?.Invoke(totalRegenPerSec);
                //MSDebug.LogConsole($"total regen/sec={totalRegenPerSec}");
            }
        }
        #endregion

        #region regen logging
        private void TickRegenerators()
        {
            float regenThisCycle = 0f;

            foreach (var regen in regenerators)
            {
                if (regen != null && regen.IsRegenerating)
                {
                    var contribution = regen.RegenPerSec * tickInterval;
                    regenThisCycle += contribution;
                    Vector3 pos = regen.Position + Vector3.up * 5f;
                    DoFloatingText(contribution, pos);
                }
            }

            ProcessRegenIncrement(regenThisCycle);
        }

        private void OnProjectileIntercepted(TerminationContext ctx)
        {
            
            var type = ctx.Data.AmmoType;

            int change;
            switch (type)
            {
                case AmmoType.Missile:
                    change = wave.MissilePurge;
                    break;

                case AmmoType.Bomb:
                    change = wave.BombPurge;
                    break;

                case AmmoType.Minion:
                    change = wave.MinionPurge;
                    break;

                default:
                    change = wave.MissilePurge;
                    break;
            }
            
            ProcessRegenIncrement(change);
            DoFloatingText(change, ctx.ProjectilePosition);
        }

        private void ProcessRegenIncrement(float regenIncr)
        {
            TotalRegen += regenIncr;
            OnRegenProgressChanged?.Invoke(Mathf.Clamp01(RegenProgress));

            if (TotalRegen >= regenTarget)
            {
                GameControl.Instance.GameOverWonCheck(out bool hasWon);
            }            
        }

        private void DoFloatingText(float regenIncr, Vector3 pos)
        {
            if(regenIncr <= 0f) return;

            //juice
            if (FloatingText.Instance != null)
                FloatingText.Instance.Play(
                    $"+{regenIncr}", 
                    pos, 
                    floatTextGradient);
        }

        private void SetPurgeProgress(int change)
        {
            RareErfsCollected += change;
            RareErfsProgress = (float)RareErfsCollected / (float)RareErfsTarget;
            //Debug.Log($"{PurgePercentage}%");
            OnPurgeChanged?.Invoke(RareErfsProgress);
            //Debug.Log($"collected={RareErfsCollected},progress={RareErfsProgress}");
        }
        #endregion

        #region results
        public void UpdateWaveResult(WaveResult result)
        {
            //amount of infection purged
            result.RareErfs = RareErfsProgress;
        }
        #endregion
    }
}

