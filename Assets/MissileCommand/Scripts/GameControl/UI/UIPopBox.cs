using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

namespace BP.MissileCommand
{
    public class UIPopBox : MonoBehaviour
    {
        private RectTransform rect;
        private Vector2 onscreenPos, offscreenPos;

        [SerializeField] private float transitionDuration = 0.8f;

        [SerializeField] private float startOffsetY = -1100f;

        [SerializeField] private RectTransform imgRect;

        private CanvasGroup cg;

        #region lifecycle
        public void Initialise()
        {
            rect = GetComponent<RectTransform>();
            onscreenPos = rect.anchoredPosition;
            offscreenPos = new Vector2(onscreenPos.x, onscreenPos.y + startOffsetY);

            cg = GetComponent<CanvasGroup>();
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
        }
        #endregion

        #region in
        public Sequence PopIn()
        {
            cg.alpha = 0f;
            cg.blocksRaycasts = false;
            rect.anchoredPosition = offscreenPos;

            var seq = DOTween.Sequence();
            seq.Append(PopBoxIn());
            seq.Join(FadeIn());
            return seq;
        }

        private Tween PopBoxIn()
        {
            rect.DOKill();
            return rect.DOAnchorPosY(onscreenPos.y, transitionDuration)
                .SetEase(Ease.OutBounce);
        }

        private Tween FadeIn()
        {
            cg.DOKill();
            cg.alpha = 0f;

            return cg.DOFade(1f, transitionDuration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    // Re-enable UI interaction once fully visible
                    cg.interactable = true;
                    cg.blocksRaycasts = true;
                });
        }
        #endregion

        #region out
        public Sequence PopOut()
        {
            rect.DOKill();
            cg.DOKill();

            var seq = DOTween.Sequence();
            seq.Append(
                rect.DOAnchorPosY(offscreenPos.y,transitionDuration)
                .SetEase(Ease.OutSine)
                );
            seq.Append(cg.DOFade(0f, transitionDuration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    // disable UI interaction
                    cg.interactable = false;
                    cg.blocksRaycasts = false;
                })
                );
            return seq;
        }
        #endregion
    }
}
