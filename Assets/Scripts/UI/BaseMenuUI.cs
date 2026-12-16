using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    public LocalUser UserPrefab;
    public UIInputController InputPrefab;
    public bool IsUsedByAllUsers;
    public bool PersistentButtonSelection;
    public float InputDelayTime;

    [Space(10)]
    public List<Button> MenuButtons = new List<Button>();

    protected bool is_input_allowed = false;
    [HideInInspector] public int current_selection;

    protected FadeUIAnimator fade_animator;
    protected List<UIInputController> user_inputs = new List<UIInputController>();

    private int MaxPlayerCount = 2;

    [Space(10)]

    [SerializeField] protected FMODUnity.EventReference MenuSelectEvent;
    [SerializeField] protected FMODUnity.EventReference MenuReturnEvent;
    [SerializeField] protected FMODUnity.EventReference MenuMoveEvent;
    
    public virtual void OnEnable()
    {
        // Assign users to control the current menu
        user_inputs.Clear();

        List<LocalUser> users = FindObjectsByType<LocalUser>(FindObjectsSortMode.None).ToList();
        if (IsUsedByAllUsers && users.Count == 0)
        {
            for (int i = 0; i < InputSystem.devices.Count; i++)
            {
                if (i < MaxPlayerCount)
                    Instantiate(UserPrefab);
            }

            users = FindObjectsByType<LocalUser>(FindObjectsSortMode.None).ToList();
        }
        
        foreach (var user in users)
        {
            user.SwitchActionMap("UI");
            var input = user.GetComponentInChildren<UIInputController>();
            if (input == null)
            {
                input = Instantiate(InputPrefab, user.transform);
            }
            user_inputs.Add(input);
        }

        foreach (var user in user_inputs)
        {
            user.OnNavigateEvent.AddListener(MenuNavigate);
            user.OnConfirmEvent.AddListener(MenuConfirm);
            user.OnCancelEvent.AddListener(MenuCancel);
            user.OnAnyEvent.AddListener(MenuAny);
            user.OnViewerEvent.AddListener(MenuNorth);
            user.OnRotateEvent.AddListener(MenuRotate);
        }

        // Mark specific buttons as already selected upon load
        if (!PersistentButtonSelection)
        {
            current_selection = 0;
        }

        if (MenuButtons.Count > 0)
        {
            MenuButtons[current_selection].Select();
        }

        // Wait a short bit of time before allowing the player to interact with the menu
        StartCoroutine(InputDelayTimer());

        fade_animator = FindFirstObjectByType<FadeUIAnimator>();
    }

    public virtual void OnDisable()
    {
        foreach (var user in user_inputs)
        {
            user.OnNavigateEvent.RemoveListener(MenuNavigate);
            user.OnConfirmEvent.RemoveListener(MenuConfirm);
            user.OnCancelEvent.RemoveListener(MenuCancel);
            user.OnAnyEvent.RemoveListener(MenuAny);
            user.OnViewerEvent.RemoveListener(MenuNorth);
        }
    }

    public IEnumerator InputDelayTimer()
    {
        is_input_allowed = false;

        yield return new WaitForSeconds(InputDelayTime);

        is_input_allowed = true;
        StopCoroutine(InputDelayTimer());
    }

    public virtual void MenuNavigate(int user_id, Vector2 direction)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                // Perform action
                FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);

                //Debug.Log("Player " + (user_id + 1).ToString() + " is Navigating.");
            }
        }
    }

    public virtual void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                // Perform action
                FMODUnity.RuntimeManager.PlayOneShot(MenuSelectEvent);

                //Debug.Log("Player " + (user_id + 1).ToString() + " has pressed Confirm.");
            }
        }
    }

    public virtual void MenuCancel(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                // Perform action
                FMODUnity.RuntimeManager.PlayOneShot(MenuReturnEvent);

                //Debug.Log("Player " + (user_id + 1).ToString() + " has pressed Cancel.");
            }
        }
    }

    public virtual void MenuAny(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                // Perform action
                //Debug.Log("Player " + (user_id + 1).ToString() + " has pressed Any.");
            }
        }
    }

    public virtual void MenuNorth(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                // Perform action
            }
        }
    }

    public virtual void MenuRotate(int user_id, Vector2 rotation)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                // Perform action
            }
        }
    }

    public void SetButtonSelection(int i)
    {
        current_selection = i;
    }

    public void PlayFadeAnim(UnityAction action)
    {
        if (fade_animator != null)
        {
            fade_animator.PlayFadeOutAnimation(action);
        }
        else
            action.DynamicInvoke();
    }
}
