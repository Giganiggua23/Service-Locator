using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocatorTask
{
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private AudioSource globalAudioSource;
        [SerializeField] private AudioClip openPanelSound;

        private void Start()
        {
            IServiceLocator serviceLocator = new ServiceLocator();
            IFadeService fadeService = new DOTweenFadeService();
            IAudioService audioService = new AudioService(globalAudioSource);

            serviceLocator.AddService(fadeService);
            serviceLocator.AddService(audioService);

            ScoreModel scoreModel = new();

            ISaver saver = new PlayerPrefsSaver(scoreModel);
            serviceLocator.AddService(saver);

            MainPanelView mainPanelView = FindObjectOfType<MainPanelView>(true);
            SecondaryPanelView secondaryPanelView = FindObjectOfType<SecondaryPanelView>(true);

            MainPanelUIState mainPanelUIState = new(serviceLocator, mainPanelView, openPanelSound);
            SecondaryPanelUIState secondaryPanelUIState = new(serviceLocator, secondaryPanelView, openPanelSound, scoreModel);

            UISwitcher uiSwitcher = new(mainPanelUIState, secondaryPanelUIState);
            uiSwitcher.SwitchToMainPanel();
        }
    }
}
