using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResultsScreenMenuUI : BaseMenuUI
{
    // -----------------------------
    //
    // Gives players the option to start a new match or go back to the menu, at the end of a game
    //
    // -----------------------------

    private ResultsScreenUI main_ui;

    private void Awake()
    {
        main_ui = GetComponentInParent<ResultsScreenUI>();
    }

    public override void OnDisable()
    {
        base.OnDisable();

#if UNITY_EDITOR
        if (!Application.isPlaying)
            return;
#endif
    }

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

    // UI button functions can be found in ResultsScreenUI.cs
}
