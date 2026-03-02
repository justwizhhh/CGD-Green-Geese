using UnityEngine;

public class TitlescreenUI : BaseMenuUI
{
    // -----------------------------
    //
    // A simple 'Press Any Button' UI screen for the titlescreen
    //
    // -----------------------------

    [Space(10)]
    public GameObject MainMenuUI;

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

    private void LoadMainMenu()
    {
        gameObject.SetActive(false);
        MainMenuUI.SetActive(true);
    }
}
