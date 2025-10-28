using UnityEngine;

public class BasePlayerMovementNode : MonoBehaviour
{
    // -----------------------------
    //
    // Base class for movement node objects attached to the player
    // These are child objects of the main 'PlayerController' object
    //
    // -----------------------------

    [Header("Physics Toggles")]
    public float MoveForce;
    public float MaxMoveSpeed;
    public float TurnSpeed;
    public float MaxTurnSpeed;

    [Space(10)]
    public float GravityScale;

    public static float global_gravity = -9.81f;

    // Private variables
    protected Vector3 prev_move_input;
    private bool is_grounded;

    // Object references
    protected PlayerController player;
    protected PickUpMovementNode pick_up;

    private void Awake()
    {
        pick_up = GetComponent<PickUpMovementNode>();
    }

    private void OnEnable()
    {
        pick_up.enabled = false;
        player = GetComponentInParent<PlayerController>();
        
        transform.localPosition = Vector3.zero;
    }

    private void OnDisable()
    {
        if (player.gameObject.activeInHierarchy)
        {
            pick_up.enabled = true;
            player = null;

            transform.parent = null;
            transform.localScale = Vector3.one;
        }
    }

    // ------------------------------------
    // General use functions
    //
    // These should either be called in Update() or by other objects
    // ------------------------------------

    public virtual void UpdateGroundCheck()
    {
        Ray ground_ray = new Ray(player.rb.position, -Vector3.up);
        RaycastHit[] ground_check = Physics.SphereCastAll(ground_ray, player.col.size.x);

        is_grounded = false;
        foreach (RaycastHit hit in ground_check)
        {
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Foreground"))
            {
                if (hit.distance <= player.col.size.y)
                {
                    is_grounded = true;
                    break;
                }
            }
        }
    }

    public virtual void UpdateMoveDirections()
    {
        if (player.user.GameplayInput_Movement != Vector2.zero)
        {
            prev_move_input = player.user.GameplayInput_Movement;
        }
    }

    // ------------------------------------
    // Movement trigger functions
    //
    // These should be called in FixedUpdate()
    // ------------------------------------

    public virtual void UpdateGravity()
    {
        if (!is_grounded)
        {
            player.rb.AddForce(Vector3.up * global_gravity * GravityScale, ForceMode.Acceleration);
        }
    }
    public virtual void OnMove(Vector2 input) { }
}
