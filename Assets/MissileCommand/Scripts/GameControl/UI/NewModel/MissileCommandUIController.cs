using BP.MissileCommand.UIToolkit;
using DG.Tweening;
using System.Collections;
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
        [SerializeField] private SettingsPanel settingsPanel;
        [SerializeField] private EndWavePanel waveEndPanel;
        [SerializeField] private HUDPanel hudPanel;
        [SerializeField] private InterstitialPanel interstitialPanel; //just text on dark background
        
        [Header("Set in Hierarchy")]

        [field: SerializeField]
        private UICanvas loadingCanvas;

        private List<UIToolkitPanel> panels = new();

        //Gameplay UI elements
        [field: SerializeField]
        private UICanvas gameUI;
        private WaveCompleteUI waveEndUI;


        #region initialise
        public void Initialize()
        {
            ActivateAndRegisterPanels();
            StartCoroutine(HideAllExceptSplash());
        }

        private void ActivateAndRegisterPanels()
        {
            RegisterPanel(splashPanel);
            RegisterPanel(interstitialPanel);
            RegisterPanel(menuPanel);
            RegisterPanel(settingsPanel);
            RegisterPanel(reticulePanel);
            RegisterPanel(hudPanel);
            RegisterPanel(waveEndPanel);
        }

        private void RegisterPanel(UIToolkitPanel panel)
        {
            if(panel == null)
            {
                Debug.LogWarning($"panel not configured! {nameof(panel)}");
                return;
            }

            panel.gameObject.SetActive(true);
            panels.Add(panel);
        }

        private IEnumerator HideAllExceptSplash()
        {
            yield return null;
            ToggleAllPanels(splashPanel);
        }
        #endregion

        private void ToggleAllPanels(UIToolkitPanel onPanel)
        {
            foreach(var panel in panels)
            {
                panel.Toggle(panel == onPanel);
            }
        }

       #region specific app states
        public void ShowMenu()
        {
            ToggleAllPanels(menuPanel);
        }

        public void ShowSettings()
        {
            ToggleAllPanels(settingsPanel);
        }

        public void ToggleReticule(bool isActive)
        {
            reticulePanel.Toggle(isActive);
        }


        #endregion

        #region interstitial coro
        public IEnumerator OpenInterstitial(string text)
        {
            interstitialPanel.SetText(text);
            interstitialPanel.Toggle(true);
            ToggleAllPanels(interstitialPanel);
            yield return new WaitForSeconds(interstitialPanel.FadeInTime);
        }

        public IEnumerator CloseInterstitial()
        {
            ToggleAllPanels(hudPanel);
            yield return new WaitForSeconds(interstitialPanel.FadeOutTime);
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


