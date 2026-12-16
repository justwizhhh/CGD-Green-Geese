using UnityEngine;

public class ResultsScreenMenuUI : BaseMenuUI
{
    // -----------------------------
    //
    // Gives players the option to start a new match or go back to the menu, at the end of a game
    //
    // -----------------------------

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
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);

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
                FMODUnity.RuntimeManager.PlayOneShot(MenuSelectEvent);

                MenuButtons[current_selection].onClick.Invoke();
            }
        }
    }

    public override void MenuAny(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                // Perform action
            }
        }
    }

    public override void MenuCancel(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                // Perform action
            }
        }
    }

    // Note: UI button functions can be found in ResultsScreenUI.cs
}
