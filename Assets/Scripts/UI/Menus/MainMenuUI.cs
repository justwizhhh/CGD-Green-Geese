using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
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

    [Space(10)]
    public GameObject MenuCamera;
    public GameObject TitlescreenUI;

    private int current_selection;

    public override void OnEnable()
    {
        base.OnEnable();
        current_selection = 0;
        MenuButtons[0].Select();

        MenuCamera.SetActive(true);
    }

    public override void OnDisable()
    {
        base.OnDisable();

#if UNITY_EDITOR
        if (!Application.isPlaying)
            return;
#endif

        if (MenuCamera.activeSelf)
        {
            MenuCamera.SetActive(false);
        }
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

    public void TestButton()
    {
        Debug.Log("Button selected!");
    }

    public void LoadPlayerSelect()
    {
        SceneManager.LoadScene("PlayerSelect");
    }

    public void BackToTitlescreen()
    {
        gameObject.SetActive(false);
        TitlescreenUI.SetActive(true);
        Debug.Log("Back to title");
    }

    public void CloseGame()
    {
        Application.Quit();
    }
}
