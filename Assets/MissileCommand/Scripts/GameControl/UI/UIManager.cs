using UnityEngine;
using System.Collections.Generic;

namespace BP.MissileCommand
{
    public class UIManager : MonoBehaviour
    {
        [Header("Set in Hierarchy")]
        [field: SerializeField]
        private UICanvas splash;

        [field: SerializeField]
        private UICanvas loadingCanvas;

        [field: SerializeField]
        private UICanvas gameUI;

        [field: SerializeField]
        private UICanvas menuCanvas;

        private UIStateContext ctx;
        private List<UICanvas> canvases = new();

        #region initialise
        public void Initialize()
        {
            canvases.Clear();
            InitialiseCanvas(splash);
            InitialiseCanvas(loadingCanvas);
            InitialiseCanvas(gameUI);
            InitialiseCanvas(menuCanvas);
        }

        private void InitialiseCanvas(UICanvas canvas)
        {
            if (canvas == null || canvases.Contains(canvas)) return;
            canvases.Add(canvas);
            canvas.Initialise();
        }
        #endregion


        public void UpdateGameState(UIStateContext newCtx)
        {
            if (newCtx.AppState == ctx.AppState) return;
            ctx = newCtx;

            foreach(var canvas in canvases)
            {
                canvas.ToggleVisibility(IsActiveInState(ctx.AppState, canvas.ActiveState));                
            }

            return;
        }
        private bool IsActiveInState(AppState state, AppState uiStates)
        {
            return uiStates == AppState.None ? false : (uiStates & state) != 0;
        }
    }
}


