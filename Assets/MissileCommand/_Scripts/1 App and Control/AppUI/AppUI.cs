using BP.Core.Foundation.Audio;
using BP.MissileCommand.UIToolkit;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BP.MissileCommand
{
    /// <summary>
    /// Orchestrates the App-level UI (splash, menu/pause, settings)
    /// </summary>
    public class AppUI : MonoBehaviour
    {
        [Header("UI Audio Stuff")]
        [SerializeField] private UIAudioStuff audioStuff;

        [Header("UIToolkit Panels")]
        [SerializeField] private SplashPanel splashPanel;
        [SerializeField] private MenuPanel menuPanel;
        [SerializeField] private SettingsPanel settingsPanel;

        [Header("AppUI Settings")]
        [SerializeField] private float splashDelay = 1.5f;
        [SerializeField] private float fadeOutTime = 0.5f;

        #region lifecycle
        public void Initialize()
        {
            StartCoroutine(InitialisePanels());

            //register for settings clicks
            App.Input.SettingsClicked += EnterSettings;
            App.Input.SettingsDoneClicked += ShowMenu;
        }

        private IEnumerator InitialisePanels()
        {
            //init
            RegisterPanel(splashPanel);
            RegisterPanel(menuPanel);
            menuPanel.InjectUIAudioStuff(audioStuff);
            RegisterPanel(settingsPanel);

            yield return null;

            //close all except spash
            menuPanel.Toggle(false);
            settingsPanel.Toggle(false);            
        }

        private void RegisterPanel(UIToolkitPanel panel)
        {
            if (panel == null)
            {
                Debug.LogWarning($"panel not configured! {nameof(panel)}");
                return;
            }

            panel.gameObject.SetActive(true);
            panel.Initialise();
        }

        private void OnDestroy()
        {
            if (App.Input != null)
            {
                App.Input.SettingsClicked -= EnterSettings;
                App.Input.SettingsDoneClicked -= ShowMenu;
            }
        }
        #endregion

        #region AppUI: Splash, Menu + Settings
        public void SplashToMenu() => StartCoroutine(SplashToMenuTransition());

        private IEnumerator SplashToMenuTransition()
        {
            yield return new WaitForSecondsRealtime(splashDelay);
            menuPanel.Toggle(true);

            var s = DOTween.Sequence().SetUpdate(true); //set update to use realtime as game is paused
            s.Append(UIToolkitHelpers.FadeElement(
                splashPanel.Wrapper,
                1f, 0f,
                fadeOutTime,
                Ease.Linear
                ));
            yield return s.WaitForCompletion();

            splashPanel.Toggle(false);
        }

        public void ShowMenu()
        {
            if (splashPanel.IsVisible) splashPanel.Toggle(false);
            if (settingsPanel.IsVisible) settingsPanel.Toggle(false);
            menuPanel.Toggle(true);
        }

        public void HideMenu()
        {
            if (menuPanel.IsVisible) menuPanel.Toggle(false);
        }

        public void EnterSettings()
        {
            menuPanel.Toggle(false);
            settingsPanel.Toggle(true);
        }

        public void ExitSettings()
        {
            settingsPanel.Toggle(false);
            menuPanel.Toggle(true);
        }
        #endregion
    }
}


