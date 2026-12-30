using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    

    public class UpgradePanel : UIToolkitPanel
    {
        public VisualElement Wrapper { get; private set; }

        //option 1
        private Button option1Btn;
        private Image icon1;
        private Label title1, descrip1, regenScore1, bonus1;
        private UpgradeData choice1;

        //option 2
        private Button option2Btn;
        private Image icon2;
        private Label title2, descrip2, regenScore2, bonus2;
        private UpgradeData choice2;

        private UIAudioStuff audioStuff;

        #region lifecycle
        protected override void BindElements() 
        {
            Wrapper = Root.Q<VisualElement>("wrapper");

            //option1
            option1Btn = Root.Q<Button>("option1Btn");
            icon1 = Root.Q<Image>("icon1");
            title1 = Root.Q<Label>("title1");
            descrip1 = Root.Q<Label>("descrip1");
            regenScore1 = Root.Q<Label>("regenScore1");
            bonus1 = Root.Q<Label>("bonus1");

            //option2
            option2Btn = Root.Q<Button>("option2Btn");
            icon2 = Root.Q<Image>("icon2");
            title2 = Root.Q<Label>("title2");
            descrip2 = Root.Q<Label>("descrip2");
            regenScore2 = Root.Q<Label>("regenScore2");
            bonus2 = Root.Q<Label>("bonus2");

            option1Btn.clicked += () => GameControl.Instance.Input.UpgradeOptionSelected(choice1);
            option2Btn.clicked += () => GameControl.Instance.Input.UpgradeOptionSelected(choice2);
        }

        public void InjectUIAudioStuff(UIAudioStuff stuff)
        {
            audioStuff = stuff;
            audioStuff.RegisterBtn(option1Btn);
            audioStuff.RegisterBtn(option2Btn);
        }
        #endregion

        public void InjectUpgradeOffer(UpgradeOffer offer)
        {
            //option 1            
            choice1 = offer.First;
            icon1.image = choice1.Icon;
            title1.text = choice1.Name;
            descrip1.text = choice1.Description;

            string regen = $"+ {choice1.BaseRegenPerSec}/s";
            regenScore1.style.display = DisplayStyle.Flex;
            regenScore1.text = regen;

            if(choice1.HasBonus)
            {
                bonus1.style.display = DisplayStyle.Flex;
                bonus1.text = choice1.BonusDescription;
            }
            else
            {
                bonus1.style.display = DisplayStyle.None;
            }

            //option 2
            choice2 = offer.Second;
            icon2.image = choice2.Icon;
            title2.text = choice2.Name;
            descrip2.text = choice2.Description;

            regen = $"+ {choice2.BaseRegenPerSec}/s";
            regenScore2.style.display = DisplayStyle.Flex;
            regenScore2.text = regen;

            if (choice2.HasBonus)
            {
                bonus2.style.display = DisplayStyle.Flex;
                bonus2.text = choice2.BonusDescription;
            }
            else
            {
                bonus2.style.display = DisplayStyle.None;
            }

        }

    }
}
