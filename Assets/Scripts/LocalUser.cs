using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class LocalUser : MonoBehaviour
{
    // -----------------------------
    //
    // This object represents the global inputs of a player across the entire game, including menus and levels
    //
    // -----------------------------

    [Space(10)]
    [Header("UI Input Variables")]
    public Vector2 MenuInput_Movement;
    public bool MenuInput_Submit;
    public bool MenuInput_Cancel;
    public bool MenuInput_Any;
    public bool MenuInput_ArmouryInspect;
    public Vector2 MenuInput_ArmouryRotate;

    [Space(10)]
    [Header("Gameplay Input Variables")]
    public Vector2 GameplayInput_Movement;
    public bool[] GameplayInput_FaceButtons = new bool[4];
    public bool GameplayInput_leftBody;
    public bool GameplayInput_rightBody;
    public bool GameplayInput_movementDown;
    public bool GameplayInput_Pause;
    public bool GameplayInput_PauseQuitLeft;
    public bool GameplayInput_PauseQuitRight;

    public Action<int, bool> OnFaceButtonPressed;
    public Action<bool> OnPauseButtonPressed;

    public PlayerInput input;
    public enum ControllerType
    {
        Default, XBox, Playstation, Switch
    };
    public ControllerType controllerType;

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        if (!input.actions.enabled)
        {
            input.actions.Enable();
        }
    }

    public void SwitchActionMap(string action_map_name)
    {
        input.SwitchCurrentActionMap(action_map_name);
    }

    // Menu inputs
    public void OnNavigate(InputValue value)
    {
        Vector2 originalInput = value.Get<Vector2>();
        Vector2 truncatedInput = new Vector2(
            Mathf.Round(originalInput.x * 10) / 10,
            Mathf.Round(originalInput.y * 10) / 10);

        MenuInput_Movement = truncatedInput;
    }

    public void OnSubmit(InputValue value)
    {
        MenuInput_Submit = value.isPressed;
    }

    public void OnCancel(InputValue value)
    {
        MenuInput_Cancel = value.isPressed;
    }

    public void OnAny(InputValue value)
    {
        MenuInput_Any = value.isPressed;
    }

    public void OnArmouryInspect(InputValue value)
    {
        MenuInput_ArmouryInspect = value.isPressed;
    }

    public void OnArmouryRotate(InputValue value)
    {
        Vector2 originalInput = value.Get<Vector2>();
        Vector2 truncatedInput = new Vector2(Mathf.Round(originalInput.x * 10) / 10, MathF.Round(originalInput.y * 10) / 10);
        MenuInput_ArmouryRotate = truncatedInput;
    }

    // Gameplay inputs
    public void OnMove(InputValue value)
    {
        Vector2 originalInput = value.Get<Vector2>();
        Vector2 truncatedInput = new Vector2(
            Mathf.Round(originalInput.x * 10) / 10,
            Mathf.Round(originalInput.y * 10) / 10);

        GameplayInput_Movement = truncatedInput;
    }

    public void OnJoyButtonSouth(InputValue value)
    {
        GameplayInput_FaceButtons[0] = value.isPressed;
        OnFaceButtonPressed?.Invoke(0, value.isPressed);
    }

    public void OnJoyButtonEast(InputValue value)
    {
        GameplayInput_FaceButtons[1] = value.isPressed;
        OnFaceButtonPressed?.Invoke(1, value.isPressed);
    }

    public void OnJoyButtonWest(InputValue value)
    {
        GameplayInput_FaceButtons[2] = value.isPressed;
        OnFaceButtonPressed?.Invoke(2, value.isPressed);
    }

    public void OnJoyButtonNorth(InputValue value)
    {
        GameplayInput_FaceButtons[3] = value.isPressed;
        OnFaceButtonPressed?.Invoke(3, value.isPressed);
    }

    public void OnAttachBodyRight(InputValue value)
    {
        GameplayInput_rightBody = value.isPressed;
    }

    public void OnAttachBodyLeft(InputValue value)
    {
        GameplayInput_leftBody = value.isPressed;
    }

    public void OnAttachMovement(InputValue value)
    {
        GameplayInput_movementDown = value.isPressed;
    }

    public void OnPause(InputValue value)
    {
        GameplayInput_Pause = value.isPressed;
        OnPauseButtonPressed?.Invoke(value.isPressed);
    }

    public void OnPauseQuitLeft(InputValue value)
    {
        GameplayInput_PauseQuitLeft = value.isPressed;
    }

    public void OnPauseQuitRight(InputValue value)
    {
        GameplayInput_PauseQuitRight = value.isPressed;
    }
}
