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

    /// <summary>
    /// This is the orchestrator. It knows what different subsidiary modules do.
    /// It also knows the capabilities of the children e.g. WaveEndSequence
    /// And it understands the data structures for the game like LevelState and WaveData
    /// </summary>
    public class MissileCommandUIController : MonoBehaviour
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
        [SerializeField] private SplashPanel splashPanel;
        [SerializeField] private MenuPanel menuPanel;
        [SerializeField] private ReticulePanel reticulePanel;
        [SerializeField] private SettingsPanel settingsPanel;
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
            RegisterPanel(splashPanel);
            RegisterPanel(blockingAlert);
            RegisterPanel(menuPanel);
            menuPanel.InjectUIAudioStuff(audioStuff);
            RegisterPanel(settingsPanel);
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
            menuPanel.Toggle(false);
            settingsPanel.Toggle(false);
            reticulePanel.Toggle(false);
            hudPanel.Toggle(false);
            waveEndPanel.Toggle(false);
            inGameAlert.Toggle(false);
            upgrades.Toggle(false);

            //register for settings clicks
            PlayerInputRouter.SettingsClicked += ShowSettings;
            PlayerInputRouter.SettingsDoneClicked += ShowMenu;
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

        #region AppUI: Splash, Menu + Settings
        public void FirstMenuTransition() => StartCoroutine(SplashToMenuTransition());

        private IEnumerator SplashToMenuTransition()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            menuPanel.Toggle(true);
            KickOffMusic();

            var s = DOTween.Sequence().SetUpdate(true); //set update to use realtime as game is paused
            s.Append(UIToolkitHelpers.FadeElement(
                splashPanel.Wrapper,
                1f,
                0f,
                defaultFadeOut,
                Ease.Linear
                ));
            yield return s.WaitForCompletion();

            splashPanel.Toggle(false);
        }

        public void ShowMenu()
        {
            if (splashPanel.IsVisible) splashPanel.Toggle(false);
            if (settingsPanel.IsVisible) settingsPanel.Toggle(false);
            if (MetaState.GameInProgress) HideGameplayUI();
            menuPanel.Toggle(true);
        }

        public void HideMenu()
        {
            if (menuPanel.IsVisible) menuPanel.Toggle(false);
        }

        public void ShowSettings()
        {
            menuPanel.Toggle(false);
            settingsPanel.Toggle(true);
        }
        #endregion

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

        #region AppUI: Overlay Alert / Loading Screen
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
        #endregion
    }
}


