using BP.MissileCommand.UIToolkit;
using UnityEngine.UIElements;

namespace BP.MissileCommand
{
    public class SettingsPanel : UIToolkitPanel
    {
        private SettingsPanelAudio audio;
        private Button doneBtn;

        protected override void BindElements()
        {
            audio = GetComponent<SettingsPanelAudio>();

            doneBtn = Root.Q<Button>("settingsDoneBtn");
            doneBtn.clicked += () => PlayerInputRouter.RequestSettingsDone();
        }

        protected override void OnShow()
        {
            audio.OnShow();
        }

        protected override void OnHide()
        {
            audio.OnHide();
        }
    }
}
