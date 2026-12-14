using BP.Core.Foundation.Audio.WebGL;
using BP.Core.Foundation.Audio.FMOD;
using BP.Core.Foundation.Audio.UnityAudio;

namespace BP.Core.Foundation.Audio
{
    public static class InitialiserFactory
    {
        public static void ConstructInitialiser(
            AudioPlatform platform,
            AudioInitAssets assets,
            out AudioSystemInitialiser initialiser)
        {
            switch (platform)
            {
                case AudioPlatform.WebGL:
                    initialiser = new WebGLInitialiser();
                    break;

                case AudioPlatform.UnityAudio:
                    initialiser = new UnityAudioInitialiser();
                    break;

                case AudioPlatform.FMOD:
                    initialiser = new FMODInitialiser();
                    break;

                default:
                    initialiser = new WebGLInitialiser();
                    break;
            }
            

            initialiser.Setup(assets);
        }
    }
}

