using UnityEngine;
using UnityEngine.InputSystem;

public class User : MonoBehaviour
{
    // -----------------------------
    //
    // This object represents the global inputs of a player across the entire game, including menus and levels
    //
    // -----------------------------

    [Space(10)]
    [Header("UI Input Variables")]
    public bool MenuInput_Confirm;

    [Space(10)]
    [Header("Gameplay Input Variables")]
    public Vector2 GameplayInput_Movement;
    public bool GameplayInput_Jump;
    
    public PlayerInput input;

    private void Awake()
    {
        input = GetComponent<PlayerInput>();

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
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
    public void OnSubmit(InputValue value)
    {
        MenuInput_Confirm = value.isPressed;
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

    public void OnJump(InputValue value)
    {
        GameplayInput_Jump = value.isPressed;
    }
}
