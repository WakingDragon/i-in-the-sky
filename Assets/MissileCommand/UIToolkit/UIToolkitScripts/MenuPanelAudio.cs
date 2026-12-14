using BP.MissileCommand.UIToolkit;
using UnityEngine.UIElements;
using UnityEngine;
using BP.Core.Foundation.Audio;

namespace BP.MissileCommand
{
    public class MenuPanelAudio : MonoBehaviour, IPanelRootObserver
    {
        [SerializeField] private AudioKey btnHoverSfx;
        [SerializeField] private AudioKey btnClickSfx;
        //private VisualElement root;
        private Button continueBtn;
        private Button newGameBtn;
        private Button settingsBtn;

        public void InjectRoot(VisualElement root)
        {
            continueBtn = root.Q<Button>("menuContinueBtn");
            newGameBtn = root.Q<Button>("menuNewGameBtn");
            settingsBtn = root.Q<Button>("menuSettingsBtn");

            //click events
            continueBtn.clicked += () => btnClickSfx.Play();
            newGameBtn.clicked += () => btnClickSfx.Play();
            settingsBtn.clicked += () => btnClickSfx.Play();

            //hover events
            continueBtn.RegisterCallback<PointerEnterEvent>(evt =>
            {
                btnHoverSfx.Play();
            });
            newGameBtn.RegisterCallback<PointerEnterEvent>(evt =>
            {
                btnHoverSfx.Play();
            });
            settingsBtn.RegisterCallback<PointerEnterEvent>(evt =>
            {
                btnHoverSfx.Play();
            });
        }
    }
}
