using UnityEngine;

namespace BP.Core.Modules.FXPlayer
{
    public static class FX
    {
        public static FXPlayer Player { get; private set; }

        public static void RegisterFXPlayer(FXPlayer player)
        {
            Player = player;
        }
    }
}
