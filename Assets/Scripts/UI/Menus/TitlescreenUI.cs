using UnityEngine;

public class TitlescreenUI : BaseMenuUI
{
    // -----------------------------
    //
    // A simple 'Press Any Button' UI screen for the titlescreen
    //
    // -----------------------------

    [Space(10)]
    public MainMenuUI MainMenuUIObject;

    public void Start()
    {
        FMODUnity.RuntimeManager.GetBus("Bus:/Sounds").stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);

        if (MainMenuResetter.instance != null)
        {
            MainMenuUIObject.current_selection = MainMenuResetter.instance.MenuSelection;
            LoadMainMenu();

            Destroy(MainMenuResetter.instance.gameObject);
        }
        else
        {
            FMODUnity.RuntimeManager.GetBus("Bus:/Music").stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
        }
    }

    public override void MenuAny(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                PlayFadeAnim(LoadMainMenu);
            }
        }
    }

    /* Not needed anymore, quitting functionality moved to Main Menu screen
    public override void MenuCancel(int user_id)
    {
        base.MenuCancel(user_id);
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                Application.Quit();
            }
        }
    }*/

    private void LoadMainMenu()
    {
        gameObject.SetActive(false);
        MainMenuUIObject.gameObject.SetActive(true);
    }
}
