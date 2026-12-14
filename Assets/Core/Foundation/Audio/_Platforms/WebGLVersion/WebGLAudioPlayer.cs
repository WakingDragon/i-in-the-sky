namespace BP.Core.Foundation.Audio.WebGL
{
    public class WebGLAudioPlayer : IAudioPlayer
    {
        private IAudioPool pool;
        private WebGLMixer mixer;

        public void Initialise(
            IAudioPool pool, 
            AudioMasterSettingsAsset asset,
            IMixer mixer)
        {
            this.pool = pool;
            this.mixer = (WebGLMixer)mixer;
        }

        public IAudioInstance FetchAndPlay(IAudioRequest request)
        {
            //TODO here we can assess the importance of the request and funnel via things like allocated audio sources for soundtrack etc.

            //set mixer channel
            request = mixer.SetRequestMixerData(request);          

            //fetch from pool
            var instance = pool.GetInstance(request);

            //set up instances
            instance.Initialise(request);

            //move to somewhere if required
            instance.Play();
            return instance;
        }
    }
}
