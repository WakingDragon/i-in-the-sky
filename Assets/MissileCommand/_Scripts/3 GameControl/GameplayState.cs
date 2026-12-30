namespace BP.MissileCommand
{
    /// <summary>
    /// This defines what state the gameplay is in
    /// Dormant = no game is active
    /// SettingUp = starting the level, putting in place the pieces etc. should control a loading screen where there is nothing to show. can show some UI. the first level will just be a special case where things are reset.
    /// Playing = game is active. stays on Playing during Pause
    /// Completing = amass scores, calculate infection changes, etc. Win/Lose are special cases of this phase.
    /// </summary>
    public enum GameplayState
    {
        Dormant,
        SettingUp,
        Playing,
        Completing
    }
}
