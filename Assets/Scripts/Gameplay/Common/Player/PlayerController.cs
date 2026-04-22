using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    public bool IsMovementActive = true;
    public bool movementAbility = false;
    public bool IsPlayerInvincible = false;
    public bool IsPlayerBeingPushed = false;
    public bool IsPlayerAbleToMove = true;

    [Space()]
    [Header("REQUIRED")]
    public AttachNodeManager _nodeManager;
    public MeshRenderer MainBodyMesh;
    public MeshRenderer HighlightRingMesh;
    public Owner _owner;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference weldEvent;

    [HideInInspector] public string LayerNameCache;

    // Component/child references
    [HideInInspector] public LocalUser user;

    [HideInInspector] public CinemachineBrain cam;
    [HideInInspector] public PlayerHealth health;
    [HideInInspector] public AttachNodeManager nodeManager;

    [HideInInspector] public BoxCollider main_col;
    [HideInInspector] public List<Collider> child_cols = new List<Collider>();
    [HideInInspector] public Rigidbody rb;

    [HideInInspector] public Animator anim;

    [HideInInspector] public List<BasePlayerState> states = new List<BasePlayerState>();

    [HideInInspector] public Color nodeUIColour;
    [HideInInspector] public Gamepad thisController;

    private void Awake()
    {
        user = GetComponentInParent<LocalUser>();
        user.OnFaceButtonPressed += OnFaceButtonPress;
        user.OnPauseButtonPressed += OnPause;

        health = GetComponentInParent<PlayerHealth>();
        nodeManager = GetComponentInChildren<AttachNodeManager>();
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
                if (movementAbility)
                    _nodeManager.OnInputMovementAction(pressed);
            }
            else
            {
                _nodeManager.OnInputWeapon(button, pressed);
            }
        }
    }

    private void OnPause(bool value)
    {
        GameplayController.instance.UpdatePause(user.GameplayInput_PauseQuitLeft && user.GameplayInput_PauseQuitRight);
    }

    private void Update()
    {
        // Movement actions
        if (_nodeManager._movement_node != null)
        {
            _nodeManager._movement_node.UpdateMoveDirections();
            _nodeManager._movement_node.UpdateGroundCheck();
            _nodeManager._movement_node.UpdateSlopeMovement();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_nodeManager._movement_node != null)
        {
            // If colliding with the player, make sure this collision only happens with the player's body
            if (collision.gameObject.CompareTag("Player"))
            {
                if (collision.gameObject.GetComponentInParent<PlayerController>() != null)
                {
                    _nodeManager._movement_node.ForcePlayerAwayFromObject(collision);
                }
            }
            else
            {
                _nodeManager._movement_node.ForcePlayerAwayFromObject(collision);
            }
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (_nodeManager._movement_node != null)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                if (collision.gameObject.GetComponentInParent<PlayerController>() != null)
                {
                    _nodeManager._movement_node.ForcePlayerAwayFromObject(collision);
                }
            }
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
                if (IsMovementActive)
                {
                    _nodeManager._movement_node.OnMove(user.GameplayInput_Movement);
                }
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
        StartCoroutine(UpdateNodeManagerUICamera());
    }

    private IEnumerator UpdateNodeManagerUICamera()
    {
        yield return new WaitForEndOfFrame();
        nodeManager.UpdateCameraRef();
    }

    public void AssignRingColour(Color new_colour)
    {
        // Assign the player's highlight ring a unique colour if they are Player 1 or 2
        if (HighlightRingMesh != null)
            HighlightRingMesh.material.SetColor("_BaseColor", new_colour);
    }

    public void AssignRingFlashSpeed(float new_speed)
    {
        if (HighlightRingMesh != null)
            HighlightRingMesh.material.SetFloat("_FlashSpeed", new_speed);
    }

    public void AssignUIColour(Color new_colour)
    {
        nodeUIColour = new_colour;
    }

    public void AssignMaterial(Material new_material)
    {
        MainBodyMesh.materials.Append(new_material);

        MeshRenderer[] meshes = GetComponentsInChildren<MeshRenderer>(true);
        UpdateMaterialID(meshes);
    }

    public void AssignCollisionLayer(string layer_name)
    {
        var colliders = transform.GetComponentsInChildren<Collider>();

        foreach (var col in colliders)
        {
            col.gameObject.layer = LayerMask.NameToLayer(layer_name);
        }

        LayerNameCache = layer_name;
    }

    public void ToggleCollisionWithOtherPlayer(string opponent_player_layer, bool ignore)
    {
        var colliders = transform.GetComponentsInChildren<Collider>();
        int layer = LayerMask.GetMask(opponent_player_layer);

        foreach (var col in colliders)
        {
            if (ignore)
                col.excludeLayers |= layer;
            else
                col.excludeLayers &= ~layer;
        }
    }

    public void UpdateMaterialID(MeshRenderer[] meshes) 
    {
        foreach (MeshRenderer mesh in meshes)
        {
            Material[] materials = mesh.materials;
            foreach(Material mat in materials) 
            {
                mat.SetFloat("_LocalPlayerID", (int)_owner);
            }            
        }
    }

    public void RemoveMaterialID(MeshRenderer[] meshes) 
    {
        foreach (MeshRenderer mesh in meshes)
        {
            Material[] materials = mesh.materials;
            foreach (Material mat in materials)
            {
                mat.SetFloat("_LocalPlayerID", (int)Owner.None);
            }
        }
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
        _nodeManager.owningPlayer = gameObject;
        _nodeManager.SwitchAttackNode(new_node, number);
        FMODUnity.RuntimeManager.PlayOneShotAttached(weldEvent, gameObject);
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
        rb.linearDamping = 1;
        rb.useGravity = true;

        // Unflatten the player's movement node(s)
        foreach (Collider col in nodeManager._movement_node.GetComponentsInChildren<CapsuleCollider>())
        {
            col.gameObject.transform.localScale = Vector3.one;
        }
    }

    private void ToggleDamping()
    {
        rb.linearDamping = 100;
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
        Invoke("ToggleDamping", 0.1f);
        rb.useGravity = false;
    }

    /// <summary>
    /// Assign a player with a special status effect "state"
    /// </summary>
    /// <param name="state_type"> The state object you want to attach to the player. </param>
    /// <param name="duration"> How long the state affects the player for. Set to 0 to make state remain on the player permanently. </param>
    public void AssignPlayerState(BasePlayerState state_type, float duration, float stack_time)
    {
        var current_state = states.Find(x => x.GetType() == state_type.GetType());
        if (current_state == null)
        {
            var new_state = Instantiate(state_type, transform);
            states.Add(new_state);
            new_state.Activate(duration);
        }
        else
        {
            if (current_state.IsEffectStackable)
            {
                current_state.StackExistingEffect(stack_time);
            }
        }
    }

    /// <summary>
    /// Manually remove a specific status effect "state" from the player
    /// </summary>
    public void RemovePlayerState(BasePlayerState state_type)
    {
        BasePlayerState state = states.Find(x => x.GetType() == state_type.GetType());
        if (state != null)
        {
            state.Deactivate();
            states.Remove(state);
            Destroy(state.gameObject);
        }
    }

    /// <summary>
    /// Clears the player of all currently-active states
    /// </summary>
    public void RemoveAllPlayerStates()
    {
        for (int i = states.Count - 1; i >= 0; i--)
        {
            RemovePlayerState(states[i]);
        }
    }
}
