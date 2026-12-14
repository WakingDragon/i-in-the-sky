namespace BP.Core.Foundation.Audio
{
    /// <summary>
    /// WebGL only supports (limited) unity audio, not fmod
    /// </summary>
    public enum AudioPlatform
    {
        WebGL,
        UnityAudio,
        FMOD
    }
}
