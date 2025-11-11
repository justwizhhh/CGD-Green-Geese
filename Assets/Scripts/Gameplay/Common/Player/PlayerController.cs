using TMPro;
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

    [Space()]
    [Header("REQUIRED")]
    public AttachNodeManager _nodeManager;
    public Owner _owner;

    // Node object references
    private BasePlayerMovementNode movement_node;

    // Component references
    [HideInInspector] public LocalUser user;
    [HideInInspector] public BoxCollider col;
    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Animator anim;

    private void Awake()
    {
        movement_node = GetComponentInChildren<BasePlayerMovementNode>();
        
        user = GetComponentInParent<LocalUser>();
        user.OnFaceButtonPressed += OnFaceButtonPress;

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

                // Input
                movement_node.OnMove(user.GameplayInput_Movement);
            }

            _nodeManager.HandleInputWeapons(user);
        }
    }

    public void SwitchMovementNode(BasePlayerMovementNode new_node)
    {
        movement_node.enabled = false;

        new_node.transform.parent = transform;
        new_node.enabled = true;

        new_node.transform.localPosition = Vector3.zero;

        movement_node = new_node;
    }

    // Separate functions were made here incase weapon info needs to be reset when its equipped later down the line?
    public void SwitchAttackNode(BasePlayerAttackNode new_node, int number = 0)
    {
        _nodeManager.SwitchAttackNode(new_node, number);
    }

    public void SwitchBrainNode(BasePlayerBrainNode new_node)
    {
        //Not implemented
        Debug.LogError("Swap brain node - Not Implemented");
    }

    private void OnFaceButtonPress(int button, bool pressed) 
    {
        _nodeManager.OnInputWeapon(button, pressed);
    }
}
