using UnityEngine;

public class TitlescreenUI : BaseMenuUI
{
    // -----------------------------
    //
    // A simple 'Press Any Button' UI screen for the titlescreen
    //
    // -----------------------------

    [Space(10)]
    public GameObject MenuCamera;
    public GameObject MainMenuUI;

    public override void OnEnable()
    {
        base.OnEnable();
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

    public override void MenuAny(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                gameObject.SetActive(false);
                MainMenuUI.SetActive(true);
            }
        }
    }
}
