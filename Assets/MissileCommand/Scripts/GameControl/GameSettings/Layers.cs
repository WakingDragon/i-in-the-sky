namespace BP.MissileCommand
{
    public enum GameLayers
    {
        Default = 0,
        TransparentFX = 1,
        IgnoreRaycast = 2,
        Water = 4,
        UI = 5,
        Bases = 6,
        Enemies = 7,
        PlayerProjectiles = 8,
        EnemyProjectiles = 9,
        Terrain = 10,
        AoE = 11
    }

    public static class Layers
    {
        public static bool IsItThisLayer(int layer, GameLayers layerToCompare)
        {
            return layer == (int)layerToCompare;
        }
    }
}
