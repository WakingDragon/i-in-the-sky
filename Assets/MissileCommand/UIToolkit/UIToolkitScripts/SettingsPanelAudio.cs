using BP.MissileCommand.UIToolkit;
using UnityEngine.UIElements;
using UnityEngine;
using BP.Core.Foundation.Audio;

namespace BP.MissileCommand
{
    public class SettingsPanelAudio : MonoBehaviour, IPanelRootObserver
    {
        [SerializeField] private AudioKey masterVolTester;
        [SerializeField] private AudioKey btnHoverSfx;
        [SerializeField] private AudioKey btnClickSfx;
        private IAudioInstance audioInstance;

        private Button doneBtn;
        
        public void InjectRoot(VisualElement root)
        {
            //setup sliders
            BindVolumeSlider("masterSlider", TargetChannel.Master, root);
            BindVolumeSlider("soundtrackSlider", TargetChannel.SoundtrackMaster, root);

            //done btn
            doneBtn = root.Q<Button>("settingsDoneBtn");
            doneBtn.clicked += () => btnClickSfx.Play();
            doneBtn.RegisterCallback<PointerEnterEvent>(evt =>
            {
                btnHoverSfx.Play();
            });
        }

        public void OnShow()
        {
            audioInstance = masterVolTester.Play();
        }

        public void OnHide()
        {
            if (audioInstance != null)
            {
                audioInstance.Repack();
                audioInstance = null;
            }
        }

        private void BindVolumeSlider(string elementName, TargetChannel channel, VisualElement root)
        {
            Slider slider = root.Q<Slider>(elementName);

            slider.SetValueWithoutNotify(AudioBoss.GetVolume(channel));

            slider.RegisterValueChangedCallback(evt =>
                AudioBoss.SetVolume(channel, evt.newValue));
        }
    }
}
