using System.Collections.Generic;
using UnityEngine;

public class BaseMenuUI : MonoBehaviour
{
    // -----------------------------
    //
    // A base class for all menu interfaces in the game
    //
    // Allows for menus to be interactible through Player 1 or through all Players in the game
    //
    // -----------------------------

    [Header("Generic Menu Settings")]
    public UIInputController InputPrefab;
    public bool IsUsedByAllUsers;

    private List<UIInputController> user_inputs = new List<UIInputController>();
    
    public virtual void Start()
    {
        foreach (var user in LocalUser.Instances)
        {
            UIInputController input = Instantiate(InputPrefab, user.transform);
            user_inputs.Add(input);
        }

        foreach (var user in user_inputs)
        {
            user.OnNavigateEvent.AddListener(MenuNavigate);
            user.OnConfirmEvent.AddListener(MenuConfirm);
            user.OnCancelEvent.AddListener(MenuCancel);
        }
    }

    private void OnDisable()
    {
        foreach (var user in user_inputs)
        {
            user.OnNavigateEvent.RemoveListener(MenuNavigate);
            user.OnConfirmEvent.RemoveListener(MenuConfirm);
            user.OnCancelEvent.RemoveListener(MenuCancel);
        }
    }

    public virtual void MenuNavigate(int user_id, Vector2 direction)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            Debug.Log("Player " + (user_id + 1).ToString() + " is Navigating.");
        }
    }

    public virtual void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            Debug.Log("Player " + (user_id + 1).ToString() + " has pressed Confirm.");
        }
    }

    public virtual void MenuCancel(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            Debug.Log("Player " + (user_id + 1).ToString() + " has pressed Cancel.");
        }
    }
}
