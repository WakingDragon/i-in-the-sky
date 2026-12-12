using UnityEngine;

namespace BP.MissileCommand
{
    public struct MetaStateContext
    {
        public AppState AppState;
        public bool HasLiveGame;
        public LevelState GameState;

        public override string ToString()
        {
            return $"MetaCtx: {AppState}, {GameState}, HasLiveGame={HasLiveGame}";
        }
    }
}

