using System.Collections;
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

    [Header("Player Toggles")]
    public float MaxHealthOverride;
    public float KnockbackMultiplier;

    [Space(10)]
    [Header("Physics Toggles")]
    public float MoveForce;
    public float MaxMoveSpeed;
    public float DecelerationTime = 1;
    public float MidairMoveForce;

    [Space(10)]
    public float PlayerKnockbackForce;
    public float PlayerKnockbackDamping;
    public float WallKnockbackForce;
    public float WallKnockbackAngleTolerance;
    public FMODUnity.EventReference WallKnocbackSound;
    public float KnockbackDelayTime = 0.2f;
    public float AttachUpwardsForce;

    [Space(10)]
    public float TurnSpeed;
    public float MaxTurnSpeed;
    public float TurningStopTime = 1;
    public float MidairTurnSpeed;

    [Space(10)]
    public float SlopeChangeSpeed;
    public float MidairSlopeChangeSpeed;
    public float SlopeCheckOffset;
    public float MaxSlopeAngle = 55f;

    [Space(10)]
    public float AdditionalGravityScale;
    private float global_gravity = -9.81f;

    [Space(10)]
    [Header("Current Physics Info")]
    public bool IsGrounded;

    [Space(10)]
    public float groundedRadius = 1.01f;

    [Space(10)]
    [Header("Ability Settings")]
    public float ActionCooldownTime;

    // Private variables
    protected Vector3 prev_move_input;
    protected Collider current_ground;
    protected bool can_bump = true;

    protected List<Collider> solid_colliders = new List<Collider>();

    [Space(10)]
    [Header("Action Settings")]
    public UnityEvent ActionEventAwake = new UnityEvent();
    public UnityEvent ActionEventStart = new UnityEvent();
    public UnityEvent ActionEventEnd = new UnityEvent();
    public UnityEvent ActionEventDetach = new UnityEvent();
    private BaseMovementAction action;

    [Space(10)]
    [Header("Audio Toggles")]
    [SerializeField] FMODUnity.EventReference MovementSoundEvent;

    FMOD.Studio.EventInstance MovementSound;

    // Private variables
    [SerializeField]
    protected float speed;
    protected float is_moving; //FMOD DOESNT TAKE BOOLEANS AND USES FLOATS INSTEAD.

    protected Animator anim;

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

        action = GetComponentInChildren<BaseMovementAction>();
    }

    private void GetAnimator()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim == null)
            anim = GetComponent<Animator>();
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

            GetAnimator();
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

    private void Update()
    {
        if (anim != null)
        {
            if (!player.IsPlayerBeingPushed)
            {
                anim.SetInteger("Speed", Mathf.RoundToInt(speed));
            }
            else
            {
                anim.SetInteger("Speed", 0);
            }
        }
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
        player.health.ChangeMovementNodeValues(this);
        RemoveFromGround();
        ActionEventAwake.Invoke();

        base.OnNodeActive(pointAttachedTo);
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        ActionEventDetach.Invoke();

        if (anim != null)
            anim.SetInteger("Speed", 0);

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
        Ray ground_ray = new Ray(player.rb.position, -transform.up);
        RaycastHit[] ground_check = Physics.SphereCastAll(ground_ray, groundedRadius);

        IsGrounded = false;
        current_ground = null;
        foreach (RaycastHit hit in ground_check)
        {
            if (hit.rigidbody != player.rb && 
                (hit.collider.gameObject.layer == LayerMask.NameToLayer("Foreground")
                || hit.collider.gameObject.layer == LayerMask.NameToLayer("Pickable"))
                || (hit.collider.gameObject.CompareTag("Player") && hit.collider.GetComponent<PlayerController>() == null))
            {
                if (hit.distance <= groundedRadius / 2)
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
            float right_extent = Mathf.Abs(Vector3.Dot(
                bounds.extents,
                transform.right.normalized));

            // Check each corner of the player's bounding box for sloped surfaces
            Vector3[] ray_offsets =
            {
                (transform.forward * forward_extent) + (transform.right * right_extent),
                (transform.forward * forward_extent) - (transform.right * right_extent),
                -(transform.forward * forward_extent) + (transform.right * right_extent),
                -(transform.forward * forward_extent) - (transform.right * right_extent),
                Vector3.zero
            };
            RaycastHit[] slope_checks = new RaycastHit[ray_offsets.Length];
            Vector3[] slope_hit_points = new Vector3[ray_offsets.Length];
            Vector3[] slope_hit_normals = new Vector3[ray_offsets.Length];
            Vector3 overall_slope_normal = Vector3.zero;

            for (int i = 0; i < ray_offsets.Length; i++)
            {
                bool ray_bool = Physics.Raycast(
                    player.rb.position + ray_offsets[i],
                    -transform.up,
                    out slope_checks[i],
                    Mathf.Infinity,
                    ForegroundLayer);

                if (ray_bool)
                {
                    if (!slope_checks[i].collider.gameObject.CompareTag("ForegroundWall"))
                    {
                        slope_hit_points[i] = slope_checks[i].point;
                        slope_hit_normals[i] = slope_checks[i].normal;
                    }
                }

                Debug.DrawRay(slope_hit_points[i], slope_hit_normals[i], Color.red);

                overall_slope_normal += slope_hit_normals[i];
            }

            new_up = overall_slope_normal / ray_offsets.Length;
        }

        // If the player is on too steep of a slope, set them back to their default rotation
        float angle_from_floor = Vector3.Angle(Vector3.up, new_up);
        if (angle_from_floor >= MaxSlopeAngle)
        {
            new_up = Vector3.up;
        }

        // Rotate the player towards the new "up direction"
        Quaternion current_slope_rotation = Quaternion.RotateTowards(
              player.transform.rotation,
               Quaternion.FromToRotation(player.transform.up, new_up) * player.transform.rotation,
               (IsGrounded ? SlopeChangeSpeed : MidairSlopeChangeSpeed) * Time.deltaTime);

        player.transform.rotation = current_slope_rotation;

        // Handle in physics JITTERY
        //Quaternion current_slope_rotation =
        //    Quaternion.RotateTowards(
        //       player.rb.rotation,
        //        Quaternion.FromToRotation(transform.up, new_up) * player.rb.rotation,
        //        (IsGrounded ? SlopeChangeSpeed : MidairSlopeChangeSpeed) * Time.deltaTime);

        //player.rb.MoveRotation(current_slope_rotation);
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
    public void ForcePlayerAwayFromObject(Collision collision)
    {
        if (can_bump)
        {
            // Apply knockback if you run into another player
            if (collision.gameObject.CompareTag("Player"))
            {
                Rigidbody other_player = collision.gameObject.GetComponent<Rigidbody>();
                Vector3 knockback_dir = player.rb.position - other_player.position;
                knockback_dir = new Vector3(knockback_dir.x, 0, knockback_dir.z);

                player.rb.AddForce(
                    knockback_dir.normalized * (PlayerKnockbackForce
                        * (player.rb.linearVelocity.sqrMagnitude * PlayerKnockbackDamping)),
                    ForceMode.Impulse);
                FMODUnity.RuntimeManager.PlayOneShot(WallKnocbackSound);

                StartCoroutine(StartBumpTimer());
            }
            else
            {
                // Otherwise, apply knockback based on a wall surface collision
                int layer = LayerMask.NameToLayer("Foreground");
                if (collision.gameObject.layer == layer)
                {
                    RaycastHit[] wall_check = Physics.RaycastAll(
                        player.rb.position + player.rb.linearVelocity.normalized,
                        player.transform.forward,
                        Mathf.Infinity);

                    // Iterate through and check for all horizontal surfaces that are probably walls
                    foreach (RaycastHit hit in wall_check)
                    {
                        if (hit.collider == collision.collider)
                        {
                            if (hit.collider.gameObject.CompareTag("ForegroundWall") || (hit.normal.y <= WallKnockbackAngleTolerance && hit.normal.y >= -WallKnockbackAngleTolerance))
                            {
                                float vertical_offset = 1 + hit.normal.y;
                                
                                Vector3 knockback_dir = new Vector3(hit.normal.normalized.x + vertical_offset, 0, hit.normal.normalized.z + vertical_offset);
                                player.rb.AddForce(knockback_dir.normalized * WallKnockbackForce, ForceMode.Impulse);
                                FMODUnity.RuntimeManager.PlayOneShot(WallKnocbackSound);

                                StartCoroutine(StartBumpTimer());
                                break;
                            }
                        }
                    }
                }
            }
        }
    }

    private IEnumerator StartBumpTimer()
    {
        can_bump = false;
        yield return new WaitForSeconds(KnockbackDelayTime);
        can_bump = true;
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
