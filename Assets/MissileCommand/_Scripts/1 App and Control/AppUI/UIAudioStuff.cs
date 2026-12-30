using BP.Core.Foundation.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    [System.Serializable]
    public class UIAudioStuff
    {
        [SerializeField] private AudioKey btnClickSFX;
        [SerializeField] private AudioKey btnHoverSFX;

        public void BtnClick() => btnClickSFX.Play();
        public void BtnHover() => btnHoverSFX.Play();

        public void RegisterBtn(Button btn) //does both events
        {
            RegisterClickBtn(btn);
            RegisterHoverBtn(btn);
        }

        public void RegisterClickBtn(Button btn)
        {
            btn.clicked += BtnClick;
        }

        public void RegisterHoverBtn(Button btn)
        {
            btn.RegisterCallback<PointerEnterEvent>(evt =>
            {
                BtnHover();
            });
        }
    }
}
