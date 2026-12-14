namespace BP.Core.Foundation.Audio
{
    public interface IMixer
    {
        void Initialise(AudioMasterSettingsAsset genericAsset);

        public IAudioRequest SetRequestMixerData(IAudioRequest original);

        public void SetVolume(TargetChannel channel, float value);
        public float GetVolume(TargetChannel channel);
    }
}
