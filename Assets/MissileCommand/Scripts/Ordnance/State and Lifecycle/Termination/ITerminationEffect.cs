namespace BP.MissileCommand
{ 
    /// <summary>
    /// All components that react to termination need to implement this
    /// Projectile decides what will be supplied
    /// </summary>
    public interface ITerminationEffect
    {
        TerminationReason TriggerReason { get; } //for what reason will this be triggered?
        void ApplyTerminationEffect(TerminationContext ctx);
    }
}
