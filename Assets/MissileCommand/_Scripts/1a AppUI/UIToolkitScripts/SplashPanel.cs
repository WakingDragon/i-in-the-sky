using DG.Tweening;
using UnityEngine.UIElements;
using UnityEngine;

namespace BP.MissileCommand.UIToolkit
{
    public class SplashPanel : UIToolkitPanel
    {
        [SerializeField] private float titleScale = 1.1f;
        private Label title;
        public VisualElement Wrapper { get; private set; }
        private Tween titleTween;

        protected override void BindElements() 
        {
            titleTween?.Kill();
            title = Root.Q<Label>("splashText");
            Wrapper = Root.Q<VisualElement>("splashBg");
        }

        protected override void OnShow()
        {
            if (title == null)
                return;

            titleTween?.Kill();

            titleTween = DOVirtual.Float(1f, titleScale, 2f, SetTitleScale)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        protected override void OnHide()
        {
            titleTween?.Kill();
            titleTween = null;

            if (title != null)
                SetTitleScale(1f);
        }

        private void SetTitleScale(float scale)
        {
            title.style.scale = new Scale(
                new Vector3(scale, scale, 1f));
        }
    }
}
