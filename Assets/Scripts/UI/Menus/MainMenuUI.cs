using FMOD.Studio;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : BaseMenuUI
{
    // -----------------------------
    //
    // The game's main titlescreen menu
    //
    // -----------------------------

    [Space(10)]
    public GameObject TitlescreenUI;
    public GameObject OptionsScreenUI;
    public GameObject CreditsScreenUI;

    [Space(10)]
    [Header("Music")]
    [SerializeField] FMODUnity.EventReference MainMusicEvent;
    FMOD.Studio.EventInstance MainMusic;
    [SerializeField] string musicBusString = "Bus:/Music";
    FMOD.Studio.Bus musicBus;
    [Range(0f, 1f)] public float musicVolume = 1.0f;


    public void Start()
    {
        MainMusic = FMODUnity.RuntimeManager.CreateInstance(MainMusicEvent);
        MainMusic.start();
    }


    public void Update()
    {
        musicBus.setVolume(musicVolume);
    }

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                current_selection = Mathf.Clamp(
                current_selection + (int)Mathf.Sign(direction.y * -1),
                0, MenuButtons.Count - 1);

                MenuButtons[current_selection].Select();
            } 
        }
    }

    public override void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                MenuButtons[current_selection].onClick.Invoke();
            }
        }
    }

    public override void MenuCancel(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                PlayFadeAnim(BackToTitlescreen);
            }
        }
    }

    public void LoadPlayerSelect()
    {
        PlayFadeAnim(LoadPlayerSelectAnim);
    }

    private void LoadPlayerSelectAnim()
    {
        MainMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        SceneManager.LoadScene("PlayerSelect");
    }

    public void LoadOptionsScreen()
    {
        PlayFadeAnim(LoadOptionsScreenAnim);
    }

    private void LoadOptionsScreenAnim()
    {
        gameObject.SetActive(false);
        OptionsScreenUI.SetActive(true);
    }

    public void LoadCreditsScreen()
    {
        PlayFadeAnim(LoadCreditsScreenAnim);
    }

    private void LoadCreditsScreenAnim()
    {
        gameObject.SetActive(false);
        CreditsScreenUI.SetActive(true);
    }

    public void BackToTitlescreen()
    {
        gameObject.SetActive(false);
        TitlescreenUI.SetActive(true);
    }

    public void CloseGame()
    {
        PlayFadeAnim(CloseGameAnim);
    }

    private void CloseGameAnim()
    {
        Application.Quit();
    }
}
