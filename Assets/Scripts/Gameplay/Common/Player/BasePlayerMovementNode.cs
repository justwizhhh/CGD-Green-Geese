using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BasePlayerMovementNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for movement node objects attached to the player
    //
    // -----------------------------

    public LayerMask ForegroundLayer;

    [Header("Physics Toggles")]
    public float MoveForce;
    public float MaxMoveSpeed;
    public float DecelerationTime = 1;
    public float MidairMoveForce;
    public float KnockbackForce;
    public float KnockbackAngleTolerance;
    public float AttachUpwardsForce;

    [Space(10)]
    public float TurnSpeed;
    public float MaxTurnSpeed;
    public float TurningStopTime = 1;
    public float MidairTurnSpeed;

    [Space(10)]
    public float SlopeChangeSpeed;
    public float SlopeCheckOffset;

    [Space(10)]
    public float AdditionalGravityScale;
    private float global_gravity = -9.81f;

    [Space(10)]
    [Header("Current Physics Info")]
    public bool IsGrounded;

    // Private variables
    protected Vector3 prev_move_input;
    protected Collider current_ground;

    protected List<Collider> solid_colliders = new List<Collider>();

    protected Quaternion current_slope_rotation;
    protected float current_slope_angle;

    [Space(10)]
    [Header("Action Settings")]
    public UnityEvent ActionEventStart = new UnityEvent();
    public UnityEvent ActionEventEnd = new UnityEvent();

    [Space(10)]
    [Header("Audio Toggles")]
    [SerializeField] FMODUnity.EventReference MovementSoundEvent;

    FMOD.Studio.EventInstance MovementSound;

    // Private variables
    protected float speed;
    protected float is_moving; //FMOD DOESNT TAKE BOOLEANS AND USES FLOATS INSTEAD.

    private void Awake()
    {
        Collider[] all_colliders = GetComponentsInChildren<Collider>();
        foreach (Collider collider in all_colliders)
        {
            if (!collider.isTrigger)
            {
                solid_colliders.Add(collider);
            }
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        
        if (player != null)
        {
            if (!MovementSoundEvent.IsNull)
            {
                MovementSound = FMODUnity.RuntimeManager.CreateInstance(MovementSoundEvent);
                FMODUnity.RuntimeManager.AttachInstanceToGameObject(MovementSound, gameObject, player.rb);
                MovementSound.start();
            }
        }
    }

    protected override void OnDisable()
    {
        if (MovementSound.isValid())
        {
            MovementSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        }
        base.OnDisable();     
    }

    private void Start()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void SetSpeed()
    {
        if (player.rb != null)
        {
            Vector3 speedvec;
            speedvec = player.rb.linearVelocity;
            speedvec.y *= 0;
            speed = speedvec.magnitude;
        }
            UpdateSound();
    }

    public void UpdateSound()
    {
        if (MovementSound.isValid())
        {
            float isground = IsGrounded ? 1.0f : 0.0f;
            MovementSound.setParameterByName("Is Grounded", isground);
            if (speed < 2)
            {
                speed = 0;
            }
            if (is_moving == 1.0f)
            {
                MovementSound.setParameterByName("Player Speed", speed);
            }
            else
            {
                MovementSound.setParameterByName("Player Speed", 5);
            }

                MovementSound.setParameterByName("Player Moving", is_moving);

            //Debug.Log("OnGround: " + isground.ToString() + ", Speed: " + speed.ToString() + ", Is Moving:" + is_moving.ToString());
        }
    }

    private Bounds GetPlayerBounds()
    {
        Bounds bounds = solid_colliders[0].bounds;
        bounds.center = transform.position;
        foreach (var col in solid_colliders)
        {
            bounds.Encapsulate(col.bounds);
        }
        return bounds;
    }

    // If switching nodes results in the player clipping into the ground, push them out of the floor
    private void RemoveFromGround()
    {
        UpdateGroundCheck();

        Bounds bounds = GetPlayerBounds();

        // Maths might not be fully correct here but it works for now (will re-evaluate this later)
        RaycastHit[] intersect_check = Physics.RaycastAll(bounds.center + new Vector3(0, bounds.size.y / 2, 0), -Vector3.up);
        foreach (var hit in intersect_check)
        {
            if (hit.collider == current_ground)
            {
                player.rb.position += new Vector3(0, hit.distance / 4, 0);
                player.rb.AddForce(Vector3.up * AttachUpwardsForce, ForceMode.Impulse);
                break;
            }
        }
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        RemoveFromGround();
        base.OnNodeActive(pointAttachedTo);
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);
    }

    // ------------------------------------
    // General use functions
    //
    // These should either be called in Update() or by other objects
    // ------------------------------------

    /// <summary>
    /// Gathers info on whether or not the player is on the ground (and which floor object they are currently touching)
    /// </summary>
    public virtual void UpdateGroundCheck()
    {
        Ray ground_ray = new Ray(player.rb.position, -Vector3.up);
        RaycastHit[] ground_check = Physics.SphereCastAll(ground_ray, player.main_col.size.x);

        IsGrounded = false;
        current_ground = null;
        foreach (RaycastHit hit in ground_check)
        {
            if (hit.rigidbody != player.rb && hit.collider.gameObject.layer == LayerMask.NameToLayer("Foreground"))
            {
                if (hit.distance <= player.main_col.size.y / 2)
                {
                    current_ground = hit.collider;
                    IsGrounded = true;
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Gathers info on the angle of the slope the player is currently on, and rotates the player to that angle accordingly
    /// </summary>
    public virtual void UpdateSlopeMovement()
    {
        Vector3 new_up = Vector3.up;
        if (IsGrounded)
        {
            // Here, 'SlopeCheckOffset' is used to check for slopes slightly ahead of the player's
            // box collider(s) for better accuracy
            Bounds bounds = GetPlayerBounds();
            float forward_extent = Mathf.Abs(Vector3.Dot(
                bounds.extents, 
                transform.forward.normalized)) + SlopeCheckOffset;

            // Check IN FRONT of the player for sloped surfaces
            RaycastHit front_slope_check;
            Physics.Raycast(
                player.rb.position + (transform.forward * forward_extent),
                Vector3.down,
                out front_slope_check,
                Mathf.Infinity,
                ForegroundLayer);

            Vector3 front_slope_point = front_slope_check.point;
            Vector3 front_slope_normal = front_slope_check.normal;

            // Check the player's CURRENT centre position for sloped surfaces
            RaycastHit centre_slope_check;
            Physics.Raycast(
                player.rb.position,
                Vector3.down,
                out centre_slope_check,
                Mathf.Infinity,
                ForegroundLayer);

            Vector3 centre_slope_point = centre_slope_check.point;
            Vector3 centre_slope_normal = centre_slope_check.normal;

            // Check BEHIND the player for sloped surfaces
            RaycastHit back_slope_check;
            Physics.Raycast(
                player.rb.position - (transform.forward * forward_extent), 
                Vector3.down,
                out back_slope_check,
                Mathf.Infinity,
                ForegroundLayer);

            Vector3 back_slope_point = back_slope_check.point;
            Vector3 back_slope_normal = back_slope_check.normal;

            Debug.DrawRay(front_slope_point, front_slope_normal, Color.red);
            Debug.DrawRay(back_slope_point, back_slope_normal, Color.red);

            // Get the inbetween value of all three vectors
            float total_x = front_slope_normal.x + centre_slope_normal.x + back_slope_normal.x;
            float total_y = front_slope_normal.y + centre_slope_normal.y + back_slope_normal.y;
            float total_z = front_slope_normal.z + centre_slope_normal.z + back_slope_normal.z;

            new_up = new Vector3(
                total_x / 3,
                total_y / 3,
                total_z / 3);
        }

        // Rotate the player towards the new "up direction"
        current_slope_rotation =
            Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.FromToRotation(transform.up, new_up) * transform.rotation,
                SlopeChangeSpeed * Time.deltaTime);
        current_slope_angle = Vector3.Angle(Vector3.up, new_up) * Mathf.Rad2Deg;
        player.transform.rotation = current_slope_rotation;
    }

    /// <summary>
    /// Stores a cache of the movement direction the player was previously moving in a frame before
    /// </summary>
    public virtual void UpdateMoveDirections()
    {
        if (player.user.GameplayInput_Movement != Vector2.zero)
        {
            if (is_moving == 0.0f)
            {
                MovementSound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            }
            is_moving = 1.0f;

            FMOD.Studio.PLAYBACK_STATE state;
            MovementSound.getPlaybackState(out state);
            if (state == FMOD.Studio.PLAYBACK_STATE.STOPPED)
            {
                MovementSound.start();
                FMODUnity.RuntimeManager.AttachInstanceToGameObject(MovementSound, gameObject, player.rb);
            }
                prev_move_input = player.user.GameplayInput_Movement;
        }
        else
        {
            is_moving = 0.0f;
        }
    }

    /// <summary>
    /// Pushes the player away if they collide with any sort of wall
    /// </summary>
    public void ForcePlayerAwayFromWall(Collision collision)
    {
        int layer = LayerMask.NameToLayer("Foreground");
        if (collision.gameObject.layer == layer)
        {
            RaycastHit[] wall_check = Physics.SphereCastAll(
                player.rb.position,
                solid_colliders[0].bounds.size.x / 2,
                collision.GetContact(0).point - player.rb.position, 
                Mathf.Infinity);

            // Iterate through and check for all horizontal surfaces that are probably walls
            foreach (RaycastHit hit in wall_check)
            {
                if (hit.normal.y <= KnockbackAngleTolerance && hit.normal.y >= -KnockbackAngleTolerance)
                {
                    Vector3 knockback_dir = new Vector3(hit.normal.normalized.x, 0, hit.normal.normalized.z);
                    player.rb.AddForce(hit.normal.normalized * KnockbackForce, ForceMode.Impulse);
                    break;
                }
            }
        }
    }

    // ------------------------------------
    // Movement trigger functions
    //
    // These should be called in FixedUpdate()
    // ------------------------------------

    /// <summary>
    /// Applies customisable gravity forces on the player, on top of the player's default gravity
    /// </summary>
    public virtual void UpdateGravity()
    {
        if (!IsGrounded && player.rb.useGravity)
        {
            player.rb.AddForce(Vector3.up * global_gravity * AdditionalGravityScale, ForceMode.Acceleration);
        }
    }

    /// <summary>
    /// Called whenever the player presses the directional buttons associated to that movement node
    /// </summary>
    /// <param name="input"> Current movement direction </param>
    public virtual void OnMove(Vector2 input) { }

    /// <summary>
    /// Called whenever the player presses A to perform the ult-move associated with their current movement node
    /// </summary>
    /// <param name="input"> Current input state </param>
    public virtual void OnAction(bool input)
    {
        if (input)
        {
            ActionEventStart.Invoke();
        }
        else
        {
            ActionEventEnd.Invoke();
        }
    }
}
