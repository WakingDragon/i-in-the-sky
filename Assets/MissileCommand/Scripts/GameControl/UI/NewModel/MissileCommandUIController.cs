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
        [Header("UIToolkit Panels")]
        [SerializeField] private SplashPanel splashPanel;
        [SerializeField] private MenuPanel menuPanel;
        [SerializeField] private ReticulePanel reticulePanel;

        [Header("Set in Hierarchy")]

        [field: SerializeField]
        private UICanvas loadingCanvas;

        //Gameplay UI elements
        [field: SerializeField]
        private UICanvas gameUI;
        private WaveCompleteUI waveEndUI;

        private MetaStateContext metaCtx;
        private List<UICanvas> canvases = new();

        #region initialise
        public void Initialize()
        {
            canvases.Clear();
            InitialiseCanvas(loadingCanvas);
            InitialiseCanvas(gameUI);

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

       #region specific app states
        public void ShowSplash(MetaStateContext ctx)
        {
            //UpdateUIAppState(ctx); //old
            splashPanel.Toggle(true);
            menuPanel.Toggle(false);
        }

        public void ProcessSplash()
        {
            var viz = splashPanel.IsVisible;
            if(MetaState.ApplicationState is 
                AppState.None or AppState.Initialising)
            {
                if(!viz) splashPanel.Toggle(true);
            }
            else if (viz)
            {
                splashPanel.Toggle(false);
            }
            menuPanel.Toggle(false);
        }

        public void ShowMenu(MetaStateContext ctx)
        {
            var showContinue = 
                (MetaState.ApplicationState == AppState.Gameplay) 
                && MetaState.GameInProgress;
            menuPanel.Toggle(true);

            if (splashPanel.IsVisible) splashPanel.Toggle(false);
        }

        public void LoadNewGame(MetaStateContext ctx)
        {
            menuPanel.Toggle(false);
        }

        public void StartGameplay(MetaStateContext ctx)
        {
            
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


