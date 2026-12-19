using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public abstract class UIToolkitPanel : MonoBehaviour, IPanelRootProvider
    {
        private PanelRenderer panelRenderer;
        private int uiVersion = -1;
        public VisualElement Root { get; private set; }
        public bool IsRootReady { get; private set; } = false;
        public bool IsVisible { get; private set; } = false;
        public IPanelRootObserver[] rootRecipients;

        #region lifecycle
        protected void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            rootRecipients = GetComponentsInChildren<IPanelRootObserver>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        protected void OnUIReload(
            PanelRenderer renderer,
            VisualElement rootElement,
            int version)
        {
            if (version == uiVersion) return;

            Root = rootElement;
            uiVersion = version;
            ProvideRootToObservers();

            BindElements();

            IsRootReady = true;
            IsVisible = renderer.enabled;
        }

        public virtual void Initialise() { }

        private void ProvideRootToObservers()
        {
            if (rootRecipients.Length == 0 || Root == null) return;

            for (int i = 0; i < rootRecipients.Length; i++)
            {
                rootRecipients[i].InjectRoot(Root);
            }
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            IsRootReady = false;
        }
        #endregion

        protected abstract void BindElements();

        #region toggle
        public void Toggle(bool isVisible)
        {
            panelRenderer.enabled = isVisible;
            if (IsVisible == isVisible)
            {
                IsVisible = isVisible;
                return;
            }

            //only trigger events on a change
            if(isVisible)
            {
                OnShow();
            }
            else
            {
                OnHide();
            }
            IsVisible = isVisible;
        }

        protected virtual void OnShow() { }

        protected virtual void OnHide() { }
        #endregion
    }
}
