using DG.Tweening;
using UnityEngine.UIElements;
using UnityEngine;

namespace BP.MissileCommand.UIToolkit
{
    public class InterstitialPanel : UIToolkitPanel
    {
        private Label title;
        public VisualElement Wrapper { get; private set; }

        [field:SerializeField]
        public float FadeInTime { get; private set; } = 1f;

        [field: SerializeField]
        public float FadeOutTime { get; private set; } = 1f;

        protected override void BindElements() 
        {
            title = Root.Q<Label>("screenText");
            Wrapper = Root.Q<VisualElement>("wrapper");
        }

        public void SetText(string text)
        {
            title.text = text;
        }

        //protected override void OnShow()
        //{
            
        //}

        //protected override void OnHide()
        //{
            
        //}
    }
}
