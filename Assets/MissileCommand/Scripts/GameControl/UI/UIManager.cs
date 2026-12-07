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
        private UICanvas hudCanvas;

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
            InitialiseCanvas(hudCanvas);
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
            if (newCtx.State == ctx.State) return;
            ctx = newCtx;

            foreach(var canvas in canvases)
            {
                canvas.ToggleVisibility(IsActiveInState(ctx.State, canvas.ActiveState));                
            }

            return;
        }
        private bool IsActiveInState(GameState state, GameState uiStates)
        {
            return uiStates == GameState.None ? false : (uiStates & state) != 0;
        }
    }
}


