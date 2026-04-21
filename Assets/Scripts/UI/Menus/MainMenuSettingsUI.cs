using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuSettingsUI : BaseMenuUI
{
    // -----------------------------
    //
    // The settings screen on the main menu
    //
    // -----------------------------


    [Space(10)]
    public GameObject MainMenuUI;

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        base.MenuNavigate(user_id, direction);
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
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
            if (is_input_allowed && !fade_animator.is_fading)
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
            if (is_input_allowed && !fade_animator.is_fading)
            {
                PlayFadeAnim(LoadMenuScreen);
            }
        }
    }

    public void LoadMenuScreen()
    {
        gameObject.SetActive(false);
        MainMenuUI.SetActive(true);
    }
}
