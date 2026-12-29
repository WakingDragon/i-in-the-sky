using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public class HUDPanel : UIToolkitPanel
    {
        public VisualElement Wrapper { get; private set; }
        private Button pauseBtn;
        private Label scoreText;
        private Label ammoText;
        private VisualElement regenBar;

        protected override void BindElements() 
        {
            Wrapper = Root.Q<VisualElement>("hudPanel");

            pauseBtn = Root.Q<Button>("hudPauseBtn");

            scoreText = Root.Q<Label>("scoreText");

            ammoText = Root.Q<Label>("ammoText");

            regenBar = Root.Q<VisualElement>("purgeBar");
        }

        public override void Initialise()
        {
            pauseBtn.clicked += () => PlayerInputRouter.RequestPause();
            GameStats.Score.OnScoreChanged += UpdateScore;
            GameStats.PlayerAmmo.OnRemainingAmmoUpdated += UpdateAmmo;
            GameStats.Regen.OnRegenProgressChanged += UpdateRegen;
        }

        protected override void OnShow()
        {
            UpdateScore(0);
            UpdateAmmo(GameStats.PlayerAmmo.RemainingAmmo);
            UpdateRegen(GameStats.Regen.RegenProgress);
        }

        private void UpdateScore(int change)
        {
            scoreText.text = GameStats.Score.TotalScore.ToString();
        }

        private void UpdateAmmo(int ammoCount)
        {
            int safeCount = Mathf.Clamp(ammoCount,0,150);
            var display = new string('I', safeCount);
            ammoText.text = display;
        }

        private void UpdateRegen(float regenProgress01)
        {
            var regenPercent = Mathf.Round(regenProgress01 * 100f);
            regenBar.style.width = Length.Percent(regenPercent);
        }
    }
}
