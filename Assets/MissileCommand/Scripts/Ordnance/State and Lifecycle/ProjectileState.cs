namespace BP.MissileCommand
{ 
    public enum ProjectileState
    {
        Packed,
        PrepareForLaunch,
        Launched,
        HitTarget,
        Destroyed,
        ShuttingDown,
        Repacking
    }
}
