using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// This is the orchestrator. It knows what different subsidiary modules do.
    /// It also knows the capabilities of the children e.g. WaveEndSequence
    /// And it understands the data structures for the game like LevelState and WaveData
    /// </summary>
    public class MissileCommandUIController : MonoBehaviour
    {
        [Header("Set in Hierarchy")]
        [field: SerializeField]
        private UICanvas splash;

        [field: SerializeField]
        private UICanvas loadingCanvas;

        //Gameplay UI elements
        [field: SerializeField]
        private UICanvas gameUI;
        private WaveCompleteUI waveEndUI;


        [field: SerializeField]
        private UICanvas menuCanvas;

        private MetaStateContext metaCtx;
        private List<UICanvas> canvases = new();

        #region initialise
        public void Initialize()
        {
            canvases.Clear();
            InitialiseCanvas(splash);
            InitialiseCanvas(loadingCanvas);
            InitialiseCanvas(gameUI);
            InitialiseCanvas(menuCanvas);

            //orchestrated sections
            waveEndUI = gameUI.GetComponentInChildren<WaveCompleteUI>();
            waveEndUI.Initialise(gameUI);
            //Debug.Log($"has wave end ui:{waveEndUI != null}");
        }

        private void InitialiseCanvas(UICanvas canvas)
        {
            if (canvas == null || canvases.Contains(canvas)) return;
            canvases.Add(canvas);
            canvas.Initialise();
        }
        #endregion

        #region switching visibility : called to activate canvases
        private void UpdateUIAppState(MetaStateContext newCtx)
        {
            metaCtx = newCtx;
            //Debug.Log(metaCtx);

            foreach(var canvas in canvases)
            {
                canvas.ToggleVisibility(IsActiveInState(metaCtx.AppState, canvas.ActiveState));                
            }

            return;
        }
        private bool IsActiveInState(AppState state, AppState uiStates)
        {
            return uiStates == AppState.None ? false : (uiStates & state) != 0;
        }
        #endregion

        #region specific app states
        public void ShowSplash(MetaStateContext ctx)
        {
            UpdateUIAppState(ctx);
        }

        public void ShowMenu(MetaStateContext ctx)
        {
            UpdateUIAppState(ctx);
        }

        public void LoadNewGame(MetaStateContext ctx)
        {
            UpdateUIAppState(ctx);
        }

        public void StartGameplay(MetaStateContext ctx)
        {
            UpdateUIAppState(ctx);
        }


        #endregion

        #region End Wave
        public Sequence GetEndWaveSequenceStart(WaveResult result)
        {
            waveEndUI.SetWaveResult(result);

            string popTitleText = $"WAVE {result.WaveNumber} COMPLETED!";

            var s = DOTween.Sequence();
            s.Append(waveEndUI.Show(popTitleText));
            return s;
        }

        public Sequence GetEndWaveSequenceFinish()
        {
            var s = DOTween.Sequence();
            s.Append(waveEndUI.Hide());
            return s;
        }
        #endregion
    }
}


