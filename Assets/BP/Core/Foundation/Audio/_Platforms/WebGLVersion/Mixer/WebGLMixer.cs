using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace BP.Core.Foundation.Audio.WebGL
{
    public class WebGLMixer : IMixer
    {
        private AudioMixer mixer;
        private Dictionary<TargetChannel, WebGLMixerChannelSetup> channels;

        public void Initialise(AudioMasterSettingsAsset genericAsset)
        {
            if(genericAsset is not WebGLMasterSettings)
            {
                Debug.LogError($"wrong master asset supplied to mixer");
                return;
            }

            var asset = (WebGLMasterSettings)genericAsset;
            mixer = asset.Mixer;
            channels = asset.ChannelSettings;
            
        }

        public IAudioRequest SetRequestMixerData(IAudioRequest original)
        {
            var webgl = (WebGLAudioRequest)original;
            webgl.MixerChannel = channels[webgl.Parameters.MixerChannel].Group;

            return webgl;
        }

        public float GetVolume(TargetChannel channel)
        {
            var param = channels[channel].VolumeParam;
            mixer.GetFloat(param, out float db);
            return AudioF.ConvertDbTo01(db);
        }

        public void SetVolume(TargetChannel channel, float vol)
        {
            var param = channels[channel].VolumeParam;
            var db = AudioF.Convert01ToDb(vol);
            mixer.SetFloat(param, db);
        }
    }
}
