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
    public bool MenuInput_Confirm;

    [Space(10)]
    [Header("Gameplay Input Variables")]
    // Placeholder input variables, these will change once we have a more finalised control scheme
    public Vector2 GameplayInput_Movement;
    public bool GameplayInput_Attack;
    public bool GameplayInput_Interact;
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

    public void OnAttack(InputValue value)
    {
        GameplayInput_Attack = value.isPressed;
    }

    public void OnInteract(InputValue value)
    {
        GameplayInput_Interact = value.isPressed;
    }

    public void OnJump(InputValue value)
    {
        GameplayInput_Jump = value.isPressed;
    }
}
