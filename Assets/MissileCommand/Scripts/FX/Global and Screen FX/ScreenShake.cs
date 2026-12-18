using UnityEngine;
using DG.Tweening;

namespace BP.MissileCommand
{
    public class ScreenShake : MonoBehaviour
    {
        [SerializeField] private Transform shakePivot;

        private Tween shakeTween;
        private float currentStrength;

        private void Awake()
        {
            GlobalFX.SetScreenShaker(this);
            if (shakePivot == null) Debug.LogError($"No shake pivot set on screen shaker");
        }

        public void Shake(
            float strength,
            float duration,
            int vibrato = 20)
        {
            // Don't let a small shake interrupt a large one.
            if (shakeTween != null &&
                shakeTween.IsActive() &&
                strength < currentStrength)
                return;

            Clear();

            currentStrength = strength;

            shakeTween = shakePivot.DOShakePosition(
                duration,
                new Vector3(strength, strength, 0f),
                vibrato,
                randomness: 90f,
                snapping: false,
                fadeOut: true
            ).OnComplete(Clear);
        }

        public void Clear()
        {
            shakeTween?.Kill();
            shakeTween = null;

            shakePivot.localPosition = Vector3.zero;
            currentStrength = 0f;
        }

        private void OnDisable()
        {
            Clear();
        }
    }
}