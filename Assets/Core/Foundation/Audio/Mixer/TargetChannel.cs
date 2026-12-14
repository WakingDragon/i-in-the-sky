using UnityEngine;

namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// always use these names: used to map to actual channels in sub-setups
    /// e.g. Master = Master channel in Unity mixer
    /// </summary>
    public enum TargetChannel
    {
        Master,
        UI,
        SoundtrackMaster,
        Music1,
        Music2,
        Music3,
        Music4,
        SFXMaster,
        SFX1,
        SFX2
    }
}

