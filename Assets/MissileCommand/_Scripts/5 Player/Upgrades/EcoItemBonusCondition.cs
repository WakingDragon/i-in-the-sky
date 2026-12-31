namespace BP.MissileCommand
{
    /// <summary>
    /// Legend:
    /// None: Bonus, if it exists, is just flat additional per-interval bonus
    /// AllPodsOnline: bonus applied once per interval if All pods are surviving
    /// PerPodOnline: per interval, the bonus x # pods
    /// OnePodLeft: if there is exactly 1 pod left, apply bonus once per interval
    /// </summary>
    public enum EcoItemBonusCondition
    {
        None,
        AllPodsOnline,
        PerPodOnline,
        OnePodLeft
    }
}
