using DG.Tweening;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.PlayerSettings;

namespace BP.Juice.FloatingTextVFX
{
    public class FloatingTextItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text tmpText;
        private FloatingTextSettings settings;
        private FloatingText parent;
        private RectTransform rect;
        private Tween tween;
        private Vector2 startPos;
        private Gradient gradient;

        #region lifecycle
        public void Initialise(FloatingText parent, FloatingTextSettings settings)
        {
            this.parent = parent;
            this.settings = settings;
            gradient = settings.ColOverLifetime;
            rect = GetComponent<RectTransform>();
            gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            tween?.Kill();
            tween = null;
        }
        #endregion

        #region prepare methods
        public void Prepare(string text, Vector2 startPos)
        {
            Prepare(text, startPos, settings.ColOverLifetime);
        }

        public void Prepare(string text, Vector2 startPos, Gradient col)
        {
            tmpText.text = text;
            this.startPos = startPos;
            gradient = col;
            rect.anchoredPosition = startPos;
            gameObject.SetActive(false);
        }
        #endregion

        #region play anims
        public void Play()
        {
            float direction = GetDirection(startPos);

            void ApplyFrame(float t)
            {
                tmpText.color = gradient.Evaluate(t);
                rect.localScale = Vector3.one * 
                    (settings.StartSize * settings.SizeOverLifetime.Evaluate(t));

                float x = direction * 
                    settings.Drift * 
                    settings.DriftOverLife.Evaluate(t);

                float y = settings.Rise * 
                    settings.RiseOverLife.Evaluate(t);

                rect.anchoredPosition = startPos + new Vector2(x, y);
            }

            gameObject.SetActive(true);

            ApplyFrame(0f);
            tween = DOVirtual.Float(0f, 1f, settings.Lifespan, ApplyFrame)
                .SetEase(Ease.Linear)
                .OnComplete(() => parent.ItemRequestsRepool(this));
        }

        private float GetDirection(Vector2 pos)
        {
            //return pos.x > settings.ScreenWidth * 0.5f ? -1f : 1f;
            switch (settings.FloatDir)
            {
                case FloatDirection.Left:
                    return -1f;

                case FloatDirection.Right:
                    return 1f;

                default:
                    return pos.x > 0f ? -1f : 1f;
            }
            
        }
        #endregion

        public void Repack()
        {
            gameObject.SetActive(false); //killing tween/coro in ondisable
        }
    }
}
