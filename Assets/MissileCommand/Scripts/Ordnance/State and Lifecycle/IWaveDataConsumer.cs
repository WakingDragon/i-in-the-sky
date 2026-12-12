namespace BP.MissileCommand
{ 
    /// <summary>
    /// Components that want wave data will implement and receive this
    /// </summary>
    public interface IWaveDataConsumer
    {
        void ApplyWaveData(WaveData waveData);
    }
}
