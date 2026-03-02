using UnityEngine;

public class MainMenuCreditsUI : BaseMenuUI
{
    // -----------------------------
    //
    // The credits screen on the main menu
    //
    // -----------------------------

    [Space(10)]
    public GameObject MainMenuUI;

    public override void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                PlayFadeAnim(LoadMainMenu);
            }
        }
    }

    public override void MenuCancel(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                PlayFadeAnim(LoadMainMenu);
            }
        }
    }

    private void LoadMainMenu()
    {
        gameObject.SetActive(false);
        MainMenuUI.SetActive(true);
    }
}
