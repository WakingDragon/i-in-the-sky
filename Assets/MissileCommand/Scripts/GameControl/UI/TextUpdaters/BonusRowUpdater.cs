using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BP.MissileCommand
{
    public class BonusRowUpdater : MonoBehaviour
    {
        [field: SerializeField]
        private Image imageHolder;

        [field: SerializeField]
        private Sprite iconToUse;

        [field: SerializeField]
        private string defaultText;

        [field: SerializeField]
        private TMP_Text contentText;

        [field: SerializeField]
        private TMP_Text bonusText;

        public void Initialise()
        {
            imageHolder.sprite = iconToUse;
            contentText.text = $"{defaultText} remaining";
            bonusText.text = "";
        }

        public void SetBonus(int qty, int bonus)
        {
            contentText.text = $"{defaultText} remaining  X {qty}";
            bonusText.text = $"{bonus} pts!";
        }

        public Sequence FlashIn()
        {
            // Reset starting state
            contentText.alpha = 0.8f;
            contentText.transform.localScale = Vector3.one * 1.2f; // Start slightly larger
            bonusText.alpha = 0.8f;
            bonusText.transform.localScale = Vector3.one * 1.2f; // Start slightly larger

            // Kill any running tweens on this object to prevent overlap
            contentText.DOKill();
            contentText.transform.DOKill();
            bonusText.DOKill();
            bonusText.transform.DOKill();

            // Flash in
            var s = DOTween.Sequence();
            s.Append(contentText.DOFade(1f, 0.8f).SetEase(Ease.OutQuad));
            s.Join(contentText.transform.DOPunchScale(
                new Vector3(0.2f, 0.2f, 0f), 
                duration: 0.4f, 
                vibrato: 5, 
                elasticity: 0.5f));

            s.Append(bonusText.DOFade(1f, 0.8f).SetEase(Ease.OutQuad));
            s.Join(bonusText.transform.DOPunchScale(
                new Vector3(0.2f, 0.2f, 0f),
                duration: 0.4f,
                vibrato: 5,
                elasticity: 0.5f));

            return s;
        }

    }
}
