using BP.Core.Foundation.Audio;
using BP.MissileCommand.UIToolkit;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    public enum AlertType { Block, InGame } //chooses the overlay type

    public class GameUI : MonoBehaviour
    {
        [Header("Audio stuff")]
        [SerializeField] private AudioKey soundtrack;
        private IAudioInstance audioInstance;
        [SerializeField] private UIAudioStuff audioStuff;

        [Header("Design Settings")]
        [SerializeField] private Gradient defaultBgGradient;
        [SerializeField] private float defaultFadeIn = 1f;
        [SerializeField] private float defaultFadeOut = 1f;

        [Header("UIToolkit Panels")]
        [SerializeField] private ReticulePanel reticulePanel;
        [SerializeField] private WaveEndPanel waveEndPanel;
        [SerializeField] private HUDPanel hudPanel;
        [SerializeField] private InterstitialPanel blockingAlert; //just text on dark background
        [SerializeField] private InterstitialPanel inGameAlert; //text on transparent background
        [SerializeField] private UpgradePanel upgrades; 

        private List<UIToolkitPanel> panels = new();

        
        #region initialise
        public void Initialize()
        {
            StartCoroutine(InitialisePanels());
        }

        private IEnumerator InitialisePanels()
        {
            //init
            RegisterPanel(blockingAlert);
            RegisterPanel(reticulePanel);
            RegisterPanel(hudPanel);
            RegisterPanel(waveEndPanel);
            waveEndPanel.InjectUIAudioStuff(audioStuff);
            RegisterPanel(inGameAlert);
            RegisterPanel(upgrades);
            upgrades.InjectUIAudioStuff(audioStuff);

            yield return null;

            //close all except spash
            blockingAlert.Toggle(false);
            reticulePanel.Toggle(false);
            hudPanel.Toggle(false);
            waveEndPanel.Toggle(false);
            inGameAlert.Toggle(false);
            upgrades.Toggle(false);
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
        #endregion

        #region music - needs to belong somewhere else
        private void KickOffMusic()
        {
            audioInstance = soundtrack.Play();
         }
        #endregion

        public void ShowMenu()
        {
            //if (splashPanel.IsVisible) splashPanel.Toggle(false);
            //if (settingsPanel.IsVisible) settingsPanel.Toggle(false);
            if (MetaState.GameInProgress) HideGameplayUI();
            //menuPanel.Toggle(true);
        }

        #region GameUI: HUD
        public void ShowGameplayUI()
        {
            reticulePanel.Toggle(true);
            hudPanel.Toggle(true);
        }

        public void HideGameplayUI()
        {
            reticulePanel.Toggle(false);
            hudPanel.Toggle(false);
        }
        #endregion

        #region AppUI: Overlay Alert / Loading Screen ?? Game or App??
        public IEnumerator OpenOverlayAlert(string text)
        {
            blockingAlert.SetText(text);
            UIToolkitHelpers.SetGradientBackground(
                blockingAlert.Wrapper,
                defaultBgGradient);

            blockingAlert.Toggle(true);

            var s = DOTween.Sequence().SetUpdate(true); //set update to use realtime as game is paused
            s.Append(UIToolkitHelpers.FadeElement(
                blockingAlert.Wrapper,
                0f,1f,
                defaultFadeIn,
                Ease.Linear
                ));
            yield return s.WaitForCompletion();
        }

        public IEnumerator CloseOverlayAlert()
        {
            var s = DOTween.Sequence().SetUpdate(true); //set update to use realtime as game is paused
            s.Append(UIToolkitHelpers.FadeElement(
                blockingAlert.Wrapper,
                1f, 0f,
                defaultFadeOut,
                Ease.Linear
                ));
            yield return s.WaitForCompletion();
            blockingAlert.Toggle(false);
            
        }
        #endregion

        #region next wave interstitial
        public IEnumerator OpenNextWave(int waveIndex, Action onComplete)
        {
            inGameAlert.SetText($"WAVE {waveIndex+1} STARTING");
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

        #region GameUI: End Wave Sequence
        public Sequence GetEndWaveSequenceStart(WaveResult result)
        {
            waveEndPanel.SetWaveResult(result);
            waveEndPanel.Toggle(true);
            HideGameplayUI();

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

        public Sequence GetUpgradeSequenceStart(UpgradeOffer offer)
        {
            upgrades.InjectUpgradeOffer(offer);
            upgrades.Toggle(true);
            HideGameplayUI();

            var s = DOTween.Sequence();
            //s.Append(upgrades.ShowSequence());
            return s;
        }

        public void CloseUpgradePanel()
        {
            upgrades.Toggle(false);
        }
        #endregion
    }
}


