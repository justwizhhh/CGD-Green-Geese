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
                BackToTitlescreen();
            }
        }
    }

    public void LoadPlayerSelect()
    {
        SceneManager.LoadScene("PlayerSelect");
    }

    public void LoadOptionsScreen()
    {
        gameObject.SetActive(false);
        OptionsScreenUI.SetActive(true);
    }

    public void LoadCreditsScreen()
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
        Application.Quit();
    }
}
