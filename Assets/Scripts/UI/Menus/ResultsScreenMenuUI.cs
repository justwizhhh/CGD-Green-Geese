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

    [Space(10)]
    public List<Button> MenuButtons = new List<Button>();

    private int current_selection;

    private ResultsScreenUI main_ui;

    private void Awake()
    {
        main_ui = GetComponentInParent<ResultsScreenUI>();
    }

    public override void OnEnable()
    {
        base.OnEnable();
        current_selection = 0;
        MenuButtons[0].Select();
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

    // UI button functions can be found in ResultsScreenUI.cs
}
