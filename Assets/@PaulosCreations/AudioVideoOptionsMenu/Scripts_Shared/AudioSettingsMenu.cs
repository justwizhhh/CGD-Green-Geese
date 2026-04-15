using FMOD.Studio;
using PaulosMenuController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PaulosAudioMenu
{
    public class AudioSettingsMenu : MonoBehaviour
{
        [Header("The Audio Mixer Controller you are using")]
        [SerializeField] [Range(0f, 1f)] private float musicVolumeMultiplier;
        [SerializeField] string musicBusString = "Bus:/Music";
        [SerializeField] string soundBusString = "Bus:/Sounds";
        [SerializeField] string uiBusString = "Bus:/UI";
        FMOD.Studio.Bus musicBus;
        FMOD.Studio.Bus soundBus;
        FMOD.Studio.Bus uiBus;

        [Header("Select wich settings you want to use. Settings set to[UnUsed] can be removed from/disabled in the menu UI")]
    [Space(10)]
    [SerializeField]
    private SettingsUsedState musicVolumeUsed, fxVolumeUsed;

    [Space(10)]
    [SerializeField]
    private TMP_Text fxsVolumeText, musicVolumeText;
    [SerializeField]
    private Slider fxsVolumeSlider, musicVolumeSlider;

        private GameMenuController menu_controller;

        //default values
        private float currentFXsVolume = 1, currentMusicVolume = 0.7f;

    private bool initiated = false, isApplying;

        private void Awake()
        {
            menu_controller = GetComponentInParent<GameMenuController>();

            musicBus = FMODUnity.RuntimeManager.GetBus(musicBusString);
            soundBus = FMODUnity.RuntimeManager.GetBus(soundBusString);
            uiBus = FMODUnity.RuntimeManager.GetBus(uiBusString);

            LoadMenuVariables();//needs to be in Start, masterMixer not ready yet in Awake
        }

        // Use this for initialization
        void Start()
    {
            

        initiated = true;
    }

    public void UI_SetFXsVolume(Slider _slider)
    {
        if (fxVolumeUsed == SettingsUsedState.notUsed || isApplying)
            return;

        currentFXsVolume = _slider.value;
            soundBus.setVolume(currentFXsVolume);
            uiBus.setVolume(currentFXsVolume);

        fxsVolumeText.SetText("{0:0}%", _slider.value * 100);

            ApplySettings();
        }

    public void UI_SetMusicVolume(Slider _slider)
    {
        if (musicVolumeUsed == SettingsUsedState.notUsed || isApplying)
            return;

        currentMusicVolume = _slider.value;
            musicBus.setVolume(currentMusicVolume * musicVolumeMultiplier);

            musicVolumeText.SetText("{0:0}%", _slider.value * 100);

            ApplySettings();
        }

        [ContextMenu("Reset Graphics Settings")]
        public void UI_ResetToDefault()
        {
            if (isApplying)
                return;

            currentMusicVolume = 0.7f;
            currentFXsVolume = 1;
            ApplySettings();
        }

        //called when AudioMenu UIPanel is disabled or the menu is closed
        public void UI_SaveSettings()
    {
        if (!initiated)
            return;

            ApplySettings();
        SaveMenuVariables();
    }

    private void LoadMenuVariables()
    {
        if (PlayerPrefs.HasKey("fxVolume") && PlayerPrefs.HasKey("musicVolume"))
        {
            if (fxVolumeUsed == SettingsUsedState.used)
                currentFXsVolume = PlayerPrefs.GetFloat("fxVolume");//triggers the UI_SetFXsVolume function

            if (musicVolumeUsed == SettingsUsedState.used)
                currentMusicVolume = PlayerPrefs.GetFloat("musicVolume");//triggers the UI_SetMusicVolume function
        }

        ApplySettings();
    }

    private void ApplySettings()
    {
        isApplying = true;

        if (fxVolumeUsed == SettingsUsedState.used)
        {
                soundBus.setVolume(currentFXsVolume);
                uiBus.setVolume(currentFXsVolume);

                fxsVolumeSlider.value = currentFXsVolume;
            fxsVolumeText.SetText("{0:0}%", fxsVolumeSlider.value * 100);
        }

        if (musicVolumeUsed == SettingsUsedState.used)
        {
                musicBus.setVolume(currentMusicVolume * musicVolumeMultiplier);

            musicVolumeSlider.value = currentMusicVolume;
            musicVolumeText.SetText("{0:0}%", musicVolumeSlider.value * 100);
        }

        isApplying = false;
    }

    private void SaveMenuVariables()
    {
        PlayerPrefs.SetFloat("fxVolume", currentFXsVolume);
        PlayerPrefs.SetFloat("musicVolume", currentMusicVolume);
    }
}


    public enum SettingsUsedState { used, notUsed };
}

