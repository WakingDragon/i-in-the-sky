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
            GameStats.OnScoreChanged += UpdateText;
        }

        private void UpdateText(int newScore)
        {
            scoretext.text = newScore.ToString();
        }
    }
}
