namespace BP.Core.Foundation.Audio.WebGL
{
    public class WebGLAudioPlayer : IAudioPlayer
    {
        private IAudioPool pool;

        public void Initialise(IAudioPool pool)
        {
            this.pool = pool;
        }

        public void Play(IAudioRequest request)
        {
            //TODO here we can assess the importance of the request and funnel via things like allocated audio sources for soundtrack etc.

            var instance = pool.GetInstance(request);
            instance.Initialise(request);

            //move to somewhere if required
            instance.Play();
        }
    }
}
