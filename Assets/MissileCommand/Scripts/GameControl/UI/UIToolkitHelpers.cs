using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    /// <summary>
    /// Contains tweens and conversions and other useful functions
    /// </summary>
    public static class UIToolkitHelpers
    {
        #region UIToolkit helpers
        public static void SetGradientBackground(VisualElement element, Gradient gradient)
        {
            var times = new SortedSet<float>();

            foreach (var key in gradient.colorKeys)
                times.Add(key.time);

            foreach (var key in gradient.alphaKeys)
                times.Add(key.time);

            if (times.Count > 4)
                throw new ArgumentException(
                    "UI Toolkit supports up to four distinct gradient stops.",
                    nameof(gradient));

            var stops = new BackgroundGradientStop[times.Count];
            int index = 0;

            foreach (float time in times)
                stops[index++] = BackgroundGradientStop.Percent(gradient.Evaluate(time), time);

            var background = BackgroundGradient.Linear(Mathf.PI, stops);
            element.style.backgroundImage = Background.FromGradient(background);
        }
        #endregion

        #region tweens
        public static Sequence FadeElement(
            VisualElement el, 
            float startAlpha, 
            float endAlpha, 
            float duration,
            Ease ease = Ease.Linear)
        {
            var s = DOTween.Sequence();

            s.AppendCallback(() => el.style.opacity = startAlpha);

            s.Append(DOTween.To(
                () => el.style.opacity.value,
                x => el.style.opacity = x,
                endAlpha,
                duration
            ).SetEase(ease));

            return s;
        }
        #endregion
    }
}
