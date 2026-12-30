namespace BP.MissileCommand
{
    public static class MetaState
    {
        public static AppState ApplicationState { get; private set; } = AppState.None;
        public static bool GameInProgress { get; private set; } = false;
        public static GameplayState LevelState { get; private set; } = GameplayState.Dormant;

        public static void SetAppState(AppState newState) => ApplicationState = newState;
        public static void SetHasLiveGame(bool hasGame) => GameInProgress = hasGame;
        public static void SetLevelState(GameplayState newState) => LevelState = newState;
    }
}

