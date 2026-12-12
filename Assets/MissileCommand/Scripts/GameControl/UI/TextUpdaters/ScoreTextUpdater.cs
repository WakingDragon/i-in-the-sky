using UnityEngine;
using TMPro;

namespace BP.MissileCommand
{
    public class ScoreTextUpdater : MonoBehaviour, IUIComponent
    {
        [field: SerializeField]
        private TMP_Text scoretext;

        public void Initialise(UICanvas canvas)
        {
            GameStats.Score.OnScoreChanged += UpdateText;
        }

        private void UpdateText(int scoreChange)
        {
            scoretext.text = GameStats.Score.TotalScore.ToString();
        }
    }
}
