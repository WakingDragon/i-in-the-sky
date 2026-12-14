using BP.MissileCommand.UIToolkit;
using UnityEngine.UIElements;
using UnityEngine;

namespace BP.MissileCommand
{
    public class MenuPanel : UIToolkitPanel
    {
        private Button continueBtn;
        private Button newGameBtn;
        private Button settingsBtn;

        protected override void BindElements() 
        {
            continueBtn = Root.Q<Button>("menuContinueBtn");
            newGameBtn = Root.Q<Button>("menuNewGameBtn");
            settingsBtn = Root.Q<Button>("menuSettingsBtn");
            
            continueBtn.clicked += () => PlayerInputRouter.RequestContinue();
            newGameBtn.clicked += () => PlayerInputRouter.RequestNewGame();
            settingsBtn.clicked += () => PlayerInputRouter.RequestSettings();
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
