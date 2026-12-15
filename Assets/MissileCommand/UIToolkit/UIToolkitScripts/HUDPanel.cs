using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public class HUDPanel : UIToolkitPanel
    {
        private Button pauseBtn;
        private Label scoreText;
        private Label ammoText;
        private VisualElement purgeBar;

        protected override void BindElements() 
        {
            pauseBtn = Root.Q<Button>("hudPauseBtn");

            scoreText = Root.Q<Label>("scoreText");

            ammoText = Root.Q<Label>("ammoText");

            purgeBar = Root.Q<VisualElement>("purgeBar");
        }

        public override void Initialise()
        {
            pauseBtn.clicked += () => PlayerInputRouter.RequestPause();
            GameStats.Score.OnScoreChanged += UpdateScore;
            GameStats.PlayerAmmo.OnRemainingAmmoUpdated += UpdateAmmo;
            GameStats.Infection.OnPurgeChanged += UpdatePurge;
        }

        protected override void OnShow()
        {
            UpdateScore(0);
            UpdateAmmo(GameStats.PlayerAmmo.RemainingAmmo);
            UpdatePurge(GameStats.Infection.PurgePercentage);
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

        private void UpdatePurge(float purgePercent)
        {
            purgePercent = Mathf.RoundToInt(purgePercent * 100f);
            Debug.Log($"purge% received by hud:{purgePercent}");
            purgeBar.style.width = Length.Percent(purgePercent);
        }
    }
}
