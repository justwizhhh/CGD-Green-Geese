using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // -----------------------------
    //
    // The 'brain' of the player object.
    // Triggers functions for movement and attack systems attached to the player
    //
    // -----------------------------

    [Header("General Player Toggles")]
    public bool IsActive = true;

    [Space(10)]
    [Header("DEBUG / DEMO FEATURES")]
    public bool IsInCombat;
    public GameObject CombatCameraTarget;
    public float CombatRotateSpeed;
    
    // Node object references
    private BasePlayerMovementNode movement_node;

    // Component references
    [HideInInspector] public User user;
    [HideInInspector] public BoxCollider col;
    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Animator anim;

    private void Awake()
    {
        movement_node = GetComponentInChildren<BasePlayerMovementNode>();
        
        user = GetComponentInParent<User>();
        col = GetComponent<BoxCollider>();
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        // Movement actions
        if (movement_node != null)
        {
            movement_node.UpdateMoveDirections();
            movement_node.UpdateGroundCheck();
        }
    }

    private void FixedUpdate()
    {
        if (IsActive)
        {
            // Movement actions
            if (movement_node != null)
            {
                movement_node.UpdateGravity();

                // Input functions
                movement_node.OnMove(user.GameplayInput_Movement);
            }
        }
    }

    public void SwitchMovementNode(BasePlayerMovementNode new_node)
    {
        movement_node.enabled = false;

        new_node.transform.parent = transform;
        new_node.enabled = true;

        movement_node = new_node;
    }
}
