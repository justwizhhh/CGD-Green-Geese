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
    [HideInInspector] public BoxCollider col;
    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Animator anim;

    private void Awake()
    {
        user = GetComponentInParent<LocalUser>();
        user.OnFaceButtonPressed += OnFaceButtonPress;
        health = GetComponentInParent<PlayerHealth>();

        col = GetComponent<BoxCollider>();
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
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

    public void AssignCamera(CinemachineBrain new_camera)
    {
        cam = new_camera;
    }

    public void AssignMaterial(Material new_material)
    {
        transform.GetChild(0).GetComponent<MeshRenderer>().sharedMaterial = new_material;
    }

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

    private void OnFaceButtonPress(int button, bool pressed)
    {
        if (IsActive)
            _nodeManager.OnInputWeapon(button, pressed);
    }
}
