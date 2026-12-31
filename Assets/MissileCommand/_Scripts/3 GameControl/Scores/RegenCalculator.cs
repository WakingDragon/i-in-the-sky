using System;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    public static class RegenCalculator
    {
        public static float CalculateInterval(List<IRegenerator> regenerators,
            float intervalSeconds, int onlinePods, int totalPods,
            Action<IRegenerator, float> onContribution = null)
        {
            float total = 0f;
            foreach (var regen in regenerators)
            {
                if (regen == null || !regen.IsRegenerating)
                    continue;

                float amount = regen.RegenPerSec * intervalSeconds;
                if (regen is IRegenBonusProvider provider)
                {
                    int applications = provider.BonusCondition switch
                    {
                        EcoItemBonusCondition.AllPodsOnline when onlinePods > 0 && onlinePods == totalPods => 1,
                        EcoItemBonusCondition.PerPodOnline => onlinePods,
                        EcoItemBonusCondition.OnePodLeft when onlinePods == 1 => 1,
                        _ => 0
                    };
                    if (applications > 0)
                        amount += provider.Bonus * applications;
                }

                total += amount;
                onContribution?.Invoke(regen, amount);
            }
            return total;
        }
    }
}