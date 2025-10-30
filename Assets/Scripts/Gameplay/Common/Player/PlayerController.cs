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
    [Header("DEBUG / DEMO FEATURES (Will be removed soon")]
    public bool IsInCombat;
    public GameObject CombatCameraTarget;
    public float CombatRotateSpeed;
    
    // Node object references
    private BasePlayerMovementNode movement_node;
    private BasePlayerAttackNode attack_node;
    private BasePlayerBrainNode brain_node;

    // Component references
    [HideInInspector] public LocalUser user;
    [HideInInspector] public BoxCollider col;
    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Animator anim;

    private void Awake()
    {
        movement_node = GetComponentInChildren<BasePlayerMovementNode>();
        
        user = GetComponentInParent<LocalUser>();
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

        // Attack actions
        if (attack_node != null)
        {
            attack_node.OnAttack(user.GameplayInput_Attack);
        }

        // Brain actions
        if (brain_node != null)
        {
            brain_node.OnInteract(user.GameplayInput_Interact);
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

                // Input
                movement_node.OnMove(user.GameplayInput_Movement);
            }

            // Attack actions
            if (attack_node != null)
            {

            }

            // Brain actions
            if (brain_node != null)
            {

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

    // Separate functions were made here incase weapon info needs to be reset when its equipped later down the line?
    public void SwitchAttackNode(BasePlayerAttackNode new_node)
    {
        if (attack_node != null)
        {
            attack_node.enabled = false;
        }

        new_node.transform.parent = transform;
        new_node.enabled = true;

        attack_node = new_node;
    }

    public void SwitchBrainNode(BasePlayerBrainNode new_node)
    {
        if (brain_node != null)
        {
            brain_node.enabled = false;
        }

        new_node.transform.parent = transform;
        new_node.enabled = true;

        brain_node = new_node;
    }
}
