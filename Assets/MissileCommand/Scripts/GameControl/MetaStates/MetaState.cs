using Unity.VisualScripting;
using UnityEngine;

namespace BP.MissileCommand
{
    public static class MetaState
    {
        public static AppState ApplicationState { get; private set; } = AppState.None;
        public static bool GameInProgress { get; private set; } = false;
        public static LevelState LevelState { get; private set; } = LevelState.Dormant;

        public static void SetAppState(AppState newState) => ApplicationState = newState;
        public static void SetHasLiveGame(bool hasGame) => GameInProgress = hasGame;
        public static void SetLevelState(LevelState newState) => LevelState = newState;


        public static MetaStateContext GetCtx()
        {
            return new MetaStateContext()
            {
                AppState = ApplicationState,
                HasLiveGame = GameInProgress,
                GameState = LevelState
            };
        }
    }
}

