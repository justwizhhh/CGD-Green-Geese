using UnityEngine;
using UnityEngine.Events;

public class UIInputController : MonoBehaviour
{
    // -----------------------------
    //
    // This class takes LocalUser input and triggers UI button events based on them
    //
    // -----------------------------

    public float TransitionInputDelay;
    [HideInInspector] public UnityEvent<int, Vector2> OnNavigateEvent = new UnityEvent<int, Vector2>();
    [HideInInspector] public UnityEvent<int> OnConfirmEvent = new UnityEvent<int>();
    [HideInInspector] public UnityEvent<int> OnCancelEvent = new UnityEvent<int>();
    [HideInInspector] public UnityEvent<int> OnAnyEvent = new UnityEvent<int>();
    [HideInInspector] public UnityEvent<int> OnViewerEvent = new UnityEvent<int>();
    [HideInInspector] public UnityEvent<int, Vector2> OnRotateEvent = new UnityEvent<int, Vector2>();

    private int navigate_input_time;
    private int confirm_input_time;
    private int cancel_input_time;
    private int any_input_time;
    private int viewer_input_time;

    private LocalUser user;

    private void Awake()
    {
        user = GetComponentInParent<LocalUser>();
    }

    private void Update()
    {
        // Moving around
        if (user.MenuInput_Movement != Vector2.zero)
        {
            if (navigate_input_time == 0)
            {
                OnNavigateEvent.Invoke(user.input.user.index, user.MenuInput_Movement);
                user.MenuInput_Movement = Vector2.zero;
            }
            navigate_input_time++;
        }
        else
        {
            navigate_input_time = 0;
        }

        // Confirming a button select
        if (user.MenuInput_Submit)
        {
            if (confirm_input_time == 0)
            {
                OnConfirmEvent.Invoke(user.input.user.index);
                user.MenuInput_Submit = false;
            }
            confirm_input_time++;
        }
        else
        {
            confirm_input_time = 0;
        }

        // Going back
        if (user.MenuInput_Cancel)
        {
            if (cancel_input_time == 0)
            {
                OnCancelEvent.Invoke(user.input.user.index);
                user.MenuInput_Cancel = false;
            }
            cancel_input_time++;
        }
        else
        {
            cancel_input_time = 0;
        }

        // Pressing any button
        if (user.MenuInput_Any)
        {
            if (any_input_time == 0)
            {
                OnAnyEvent.Invoke(user.input.user.index);
                user.MenuInput_Any = false;
            }
            any_input_time++;
        }
        else
        {
            any_input_time = 0;
        }

        if (user.MenuInput_ArmouryInspect)
        {
            if (viewer_input_time == 0)
            {
                OnViewerEvent.Invoke(user.input.user.index);
                user.MenuInput_ArmouryInspect = false;
            }
            viewer_input_time++;
        }
        else
        {
            viewer_input_time = 0;
        }

        if (user.MenuInput_ArmouryRotate != Vector2.zero)
        {
            OnRotateEvent.Invoke(user.input.user.index, user.MenuInput_ArmouryRotate);
        }
        else
        {

        }
    }
}
