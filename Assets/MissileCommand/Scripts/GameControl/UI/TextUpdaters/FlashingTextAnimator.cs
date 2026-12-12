using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BP.MissileCommand
{
    public class FlashingTextAnimator : MonoBehaviour
    {
        [field: SerializeField]
        private string defaultText;

        [field: SerializeField]
        private TMP_Text textComponent;

        public bool ShowRow { get; private set; }

        public void Initialise()
        {
            textComponent.text = $"{defaultText}";
        }

        public void UpdateText(string txt)
        {
            textComponent.text = txt;
        }

        public Sequence FlashIn()
        {
            // Reset starting state
            textComponent.alpha = 0.8f;
            textComponent.transform.localScale = Vector3.one * 1.2f; // Start slightly larger

            // Kill any running tweens on this object to prevent overlap
            textComponent.DOKill();
            textComponent.transform.DOKill();

            // Flash in
            var s = DOTween.Sequence();
            s.Append(textComponent.DOFade(1f, 0.8f).SetEase(Ease.OutQuad));
            s.Join(textComponent.transform.DOPunchScale(
                new Vector3(0.2f, 0.2f, 0f),
                duration: 0.2f,
                vibrato: 5,
                elasticity: 0.5f));

            return s;
        }

    }
}
