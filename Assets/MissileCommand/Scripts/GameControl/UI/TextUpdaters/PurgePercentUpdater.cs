using UnityEngine;
using TMPro;
using DG.Tweening;

namespace BP.MissileCommand
{
    public class PurgePercentUpdater : MonoBehaviour, IUIComponent
    {
        [field: SerializeField]
        private TMP_Text purgeText;

        [field: SerializeField]
        private RectTransform purgebar;
        private Vector2 delta;

        #region lifecycle
        public void Initialise(UICanvas canvas)
        {
            delta = purgebar.sizeDelta;
            GameStats.Infection.OnPurgeChanged += UpdatePurge;
        }

        private void OnDestroy()
        {
            if(GameStats.Infection != null) GameStats.Infection.OnPurgeChanged -= UpdatePurge;
        }
        #endregion

        private void UpdatePurge(float newPercent)
        {
            //var displayValue = Mathf.Round(newPercent * 10000f)/100f;
            var displayValue = GameStats.Infection.InfectionRemaining;

            purgeText.text = $"{displayValue} infection remains out of {GameStats.Infection.MaxInfection}";

            //var newbarwdith = displayValue * 5f;
            //purgebar.DOKill();
            //purgebar
            //    .DOSizeDelta(new Vector2(newbarwdith, delta.y),.25f)
            //    .SetEase(Ease.Linear);
        }
    }
}
