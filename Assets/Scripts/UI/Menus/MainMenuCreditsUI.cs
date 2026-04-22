using UnityEngine;

public class MainMenuCreditsUI : BaseMenuUI
{
    // -----------------------------
    //
    // The credits screen on the main menu
    //
    // -----------------------------

    [Space(10)]
    public MainMenuUI MainMenuUIObj;

    [Space(10)]
    public GameObject[] CreditsTextBoxes;

    private int index = 0;

    public override void OnEnable()
    {
        base.OnEnable();
        
        index = 0;
        ToggleCreditsTextbox();
    }

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        base.MenuNavigate(user_id, direction);
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                if (direction.x != 0)
                {
                    index += (int)Mathf.Sign(direction.x);
                    if (index < 0)
                        index = CreditsTextBoxes.Length - 1;
                    else if (index >= CreditsTextBoxes.Length)
                        index = 0;

                    ToggleCreditsTextbox();
                }
            }
        }
    }

    public override void MenuConfirm(int user_id)
    {
        base.MenuConfirm(user_id);
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                PlayFadeAnim(LoadMainMenu);
            }
        }
    }

    public override void MenuCancel(int user_id)
    {
        base.MenuCancel(user_id);
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                PlayFadeAnim(LoadMainMenu);
            }
        }
    }

    private void LoadMainMenu()
    {
        gameObject.SetActive(false);
        MainMenuUIObj.current_selection = 3;
        MainMenuUIObj.gameObject.SetActive(true);
    }

    private void ToggleCreditsTextbox()
    {
        for (int i = 0; i < CreditsTextBoxes.Length; i++)
        {
            if (i == index)
            {
                CreditsTextBoxes[i].SetActive(true);
            }
            else
            {
                CreditsTextBoxes[i].SetActive(false);
            }
        }

        StartCoroutine(InputDelayTimer());
    }
}
