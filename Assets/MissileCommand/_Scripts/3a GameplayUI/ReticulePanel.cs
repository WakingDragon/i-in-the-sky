using BP.MissileCommand.UIToolkit;
using DG.Tweening;
using UnityEngine.UIElements;
using UnityEngine;

namespace BP.MissileCommand
{
    public class ReticulePanel : UIToolkitPanel
    {
        private VisualElement reticule;

        protected override void BindElements() 
        {
            reticule = Root.Q<VisualElement>("reticule");
        }

        protected override void OnShow() { }

        protected override void OnHide() { }

        public void SetScreenPosition(Vector2 screenPosition)
        {
            if (reticule?.panel == null)
                return;

            screenPosition.y = Screen.height - screenPosition.y;

            Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(
                reticule.panel, screenPosition);

            Vector2 position = reticule.parent.WorldToLocal(panelPosition);
            reticule.style.left = position.x;
            reticule.style.top = position.y;
        }
    }
}
