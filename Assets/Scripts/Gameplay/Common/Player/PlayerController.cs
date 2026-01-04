using NUnit.Framework;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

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

    [Space()]
    [Header("REQUIRED")]
    public AttachNodeManager _nodeManager;
    public Owner _owner;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference weldEvent;

    // Component references
    [HideInInspector] public LocalUser user;
    [HideInInspector] public CinemachineBrain cam;
    [HideInInspector] public PlayerHealth health;
    [HideInInspector] public BoxCollider main_col;
    [HideInInspector] public List<Collider> child_cols = new List<Collider>();
    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Animator anim;

    private void Awake()
    {
        user = GetComponentInParent<LocalUser>();
        user.OnFaceButtonPressed += OnFaceButtonPress;
        health = GetComponentInParent<PlayerHealth>();
        main_col = GetComponent<BoxCollider>();

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            if (!col.isTrigger)
            {
                child_cols.Add(col);
            }
        }

        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    private void OnFaceButtonPress(int button, bool pressed)
    {
        if (IsActive)
        {
            if (button == 0)
            {
                _nodeManager.OnInputMovementAction(pressed);
            }
            else
            {
                _nodeManager.OnInputWeapon(button, pressed);
            }
        }
    }

    private void Update()
    {
        // Movement actions
        if (_nodeManager._movement_node != null)
        {
            _nodeManager._movement_node.UpdateMoveDirections();
            _nodeManager._movement_node.UpdateGroundCheck();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_nodeManager._movement_node != null)
        {
            _nodeManager._movement_node.ForcePlayerAwayFromWall(collision);
        }
    }

    private void FixedUpdate()
    {
        if (IsActive)
        {
            // Movement actions
            if (_nodeManager._movement_node != null)
            {
                _nodeManager._movement_node.UpdateGravity();
                _nodeManager._movement_node.SetSpeed();
                // Input
                _nodeManager._movement_node.OnMove(user.GameplayInput_Movement);
            }

            _nodeManager.HandleInputWeapons(user);
        }
    }

    // ------------------------------------
    // 
    // Reference assignment functions
    // 
    // ------------------------------------

    public void AssignCamera(CinemachineBrain new_camera)
    {
        cam = new_camera;
    }

    public void AssignMaterial(Material new_material)
    {
        transform.GetChild(0).GetComponent<MeshRenderer>().sharedMaterial = new_material;
    }

    // ------------------------------------
    // 
    // Node switching functions
    // 
    // ------------------------------------

    public void SwitchMovementNode(BasePlayerMovementNode new_node)
    {
        _nodeManager.SwitchMovementNode(new_node);
        FMODUnity.RuntimeManager.PlayOneShotAttached(weldEvent, gameObject);
    }

    // Separate functions were made here incase weapon info needs to be reset when its equipped later down the line?
    public void SwitchAttackNode(BasePlayerAttackNode new_node, int number = 0)
    {
        _nodeManager.SwitchAttackNode(new_node, number);
        FMODUnity.RuntimeManager.PlayOneShotAttached(weldEvent, gameObject);
    }

    public void SwitchBrainNode(BasePlayerBrainNode new_node)
    {
        //Not implemented
        Debug.LogError("Swap brain node - Not Implemented");
    }

    // ------------------------------------
    // 
    // Misc. utility functions
    // 
    // ------------------------------------
    
    public void EnableCollision(bool reload_colliders)
    {
        // If nodes on player have changed since Awake, relocate all of the player's colliders again
        if (reload_colliders)
        {
            child_cols.Clear();
            foreach (Collider col in GetComponentsInChildren<Collider>())
            {
                if (!col.isTrigger)
                {
                    child_cols.Add(col);
                }
            }
        }
        
        if (child_cols.Count > 0)
        {
            foreach (Collider col in child_cols)
            {
                col.enabled = true;
            }
        }
        rb.useGravity = true;
    }

    public void DisableCollision()
    {
        if (child_cols.Count > 0)
        {
            foreach (Collider col in child_cols)
            {
                col.enabled = false;
            }
        } 
        rb.useGravity = false;
    }
}
