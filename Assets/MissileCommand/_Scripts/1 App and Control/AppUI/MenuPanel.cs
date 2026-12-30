using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public class MenuPanel : UIToolkitPanel
    {
        private Button continueBtn;
        private Button newGameBtn;
        private Button settingsBtn;
        private UIAudioStuff audioStuff;

        protected override void BindElements() 
        {
            continueBtn = Root.Q<Button>("menuContinueBtn");
            newGameBtn = Root.Q<Button>("menuNewGameBtn");
            settingsBtn = Root.Q<Button>("menuSettingsBtn");

            continueBtn.clicked += () => App.Input.MenuContinueGameClicked();
            newGameBtn.clicked += () => App.Input.MenuNewGameClicked();
            settingsBtn.clicked += () => App.Input.SettingsBtnClicked();
        }

        public void InjectUIAudioStuff(UIAudioStuff stuff)
        {
            audioStuff = stuff;
            audioStuff.RegisterBtn(continueBtn);
            audioStuff.RegisterBtn(newGameBtn);
            audioStuff.RegisterBtn(settingsBtn);
        }

        protected override void OnShow()
        {
            if(MetaState.GameInProgress)
            {
                continueBtn.style.display = DisplayStyle.Flex;
            }
            else
            {
                continueBtn.style.display = DisplayStyle.None;
            }
            
        }

        protected override void OnHide()
        {
            
        }
    }
}
