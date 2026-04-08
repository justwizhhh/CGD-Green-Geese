using UnityEngine;
using UnityEngine.SceneManagement;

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

    public override void OnEnable()
    {
        base.OnEnable();
        current_selection = 0;
        MenuButtons[current_selection].Select();
    }

    public void Start()
    {
        if (MainMenuResetter.instance == null)
        {
            MainMusic = FMODUnity.RuntimeManager.CreateInstance(MainMusicEvent);
            MainMusic.start();

            Destroy(MainMenuResetter.instance.gameObject);
        }
    }


    public void Update()
    {
        musicBus.setVolume(musicVolume);
    }

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        base.MenuNavigate(user_id, direction);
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
        base.MenuConfirm(user_id);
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
        base.MenuCancel(user_id);
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                PlayFadeAnim(BackToTitlescreen);
            }
        }
    }

    // Load player select screen

    public void LoadPlayerSelect()
    {
        PlayFadeAnim(LoadPlayerSelectAnim);
    }

    private void LoadPlayerSelectAnim()
    {
        MainMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);

        SceneManager.LoadScene("PlayerSelect");
    }

    // Load options screen (WIP)

    public void LoadOptionsScreen()
    {
        PlayFadeAnim(LoadOptionsScreenAnim);
    }

    private void LoadOptionsScreenAnim()
    {
        gameObject.SetActive(false);
        OptionsScreenUI.SetActive(true);
    }

    // Load armoury screen

    public void LoadArmoury()
    {
        PlayFadeAnim(LoadArmouryAnim);
    }

    private void LoadArmouryAnim()
    {
        //MainMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);

        SceneManager.LoadScene("Armoury");
    }

    // Load credits screen

    public void LoadCreditsScreen()
    {
        PlayFadeAnim(LoadCreditsScreenAnim);
    }

    private void LoadCreditsScreenAnim()
    {
        gameObject.SetActive(false);
        CreditsScreenUI.SetActive(true);
    }

    // Miscellaneous menu options

    public void BackToTitlescreen()
    {
        gameObject.SetActive(false);
        TitlescreenUI.SetActive(true);
    }

    public void CloseGame()
    {
        Application.Quit();
    }
}
