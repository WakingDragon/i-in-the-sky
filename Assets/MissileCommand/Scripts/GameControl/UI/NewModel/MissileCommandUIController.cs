using BP.MissileCommand.UIToolkit;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public enum AlertType { Block, InGame } //chooses the overlay type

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
        [SerializeField] private WaveEndPanel waveEndPanel;
        [SerializeField] private HUDPanel hudPanel;
        [SerializeField] private InterstitialPanel blockingAlert; //just text on dark background
        [SerializeField] private InterstitialPanel inGameAlert; //text on transparent background

        private List<UIToolkitPanel> panels = new();

        #region initialise
        public void Initialize()
        {
            ActivateRegisterInitialisePanels();
            StartCoroutine(HideAllExceptSplash());
        }

        private void ActivateRegisterInitialisePanels()
        {
            RegisterPanel(splashPanel);
            RegisterPanel(blockingAlert);
            RegisterPanel(menuPanel);
            RegisterPanel(settingsPanel);
            RegisterPanel(reticulePanel);
            RegisterPanel(hudPanel);
            RegisterPanel(waveEndPanel);
            RegisterPanel(inGameAlert);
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
            panel.Initialise();
        }

        private void ToggleAllPanels(UIToolkitPanel onPanel = null)
        {
            foreach (var panel in panels)
            {
                panel.Toggle(panel == onPanel);
            }
        }

        private IEnumerator HideAllExceptSplash()
        {
            yield return null;
            ToggleAllPanels(splashPanel);
        }
        #endregion

        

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
            blockingAlert.SetText(text);
            blockingAlert.Toggle(true);
            ToggleAllPanels(blockingAlert);
            yield return new WaitForSeconds(blockingAlert.FadeInTime);
        }

        public IEnumerator CloseInterstitial()
        {
            ToggleAllPanels(hudPanel);
            yield return new WaitForSeconds(blockingAlert.FadeOutTime);
        }
        #endregion

        #region next wave interstitial
        public IEnumerator OpenNextWave(int waveNumber, Action onComplete)
        {
            inGameAlert.SetText($"WAVE {waveNumber} STARTING");
            inGameAlert.Toggle(true);
            yield return new WaitForSeconds(inGameAlert.FadeInTime);
            onComplete();
            yield return new WaitForSeconds(3f);
            yield return CloseNextWave();
        }

        public IEnumerator CloseNextWave()
        {
            inGameAlert.Toggle(false);
            yield return new WaitForSeconds(inGameAlert.FadeOutTime);
        }
        #endregion

        #region End Wave
        public Sequence GetEndWaveSequenceStart(WaveResult result)
        {
            waveEndPanel.SetWaveResult(result);
            ToggleAllPanels(waveEndPanel);

            var s = DOTween.Sequence();
            s.Append(waveEndPanel.ShowSequence());
            return s;
        }

        public Sequence GetEndWaveSequenceFinish()
        {
            var s = DOTween.Sequence();
            s.Append(waveEndPanel.HideSequence());
            s.AppendCallback(() => waveEndPanel.Toggle(false));
            return s;
        }
        #endregion
    }
}


