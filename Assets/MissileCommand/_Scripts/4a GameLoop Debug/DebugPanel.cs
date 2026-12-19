using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BP.MissileCommand.UIToolkit
{
    public class DebugPanel : MonoBehaviour
    {
        private Label debugLabel;
        private PanelRenderer panelRenderer;
        public VisualElement Root { get; private set; }
        public bool IsRootReady { get; private set; } = false;

        #region lifecycle
        protected void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        protected void OnUIReload(
            PanelRenderer renderer,
            VisualElement rootElement,
            int version)
        {
            Root = rootElement;

            BindElements();

            IsRootReady = true;
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
        #endregion

        protected void BindElements()
        {
            debugLabel = Root.Q<Label>("debugMsg");
            debugLabel.text = "Ready...";
        }

        public void Debug(string msg, bool overwrite = false)
        {
            if(overwrite)
            {
                debugLabel.text = msg;
            }
            else
            {
                debugLabel.text += "\n" + msg;
            }
            
        }
    }
}
