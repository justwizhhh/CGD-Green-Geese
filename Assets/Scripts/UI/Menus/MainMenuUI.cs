using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : BaseMenuUI
{
    // -----------------------------
    //
    // The game's main titlescreen menu (WIP)
    //
    // -----------------------------

    [Space(10)]
    public List<Button> MenuButtons = new List<Button>();

    private int current_selection;

    public override void Start()
    {
        base.Start();
        MenuButtons[0].Select();
    }

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            current_selection = Mathf.Clamp(
                current_selection + (int)Mathf.Sign(direction.y * -1),
                0, MenuButtons.Count - 1);

            MenuButtons[current_selection].Select();
        }
    }

    public override void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            MenuButtons[current_selection].onClick.Invoke();
        }
    }

    public void TestButton()
    {
        Debug.Log("Button selected!");
    }
}
