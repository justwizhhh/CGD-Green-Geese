using System;
using System.Collections.Generic;
using UnityEngine;

public class BasePlayerMovementNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for movement node objects attached to the player
    //
    // -----------------------------

    [Header("Physics Toggles")]
    public float MoveForce;
    public float MaxMoveSpeed;
    public float DecelerationTime = 1;
    public float MidairMoveForce;

    [Space(10)]
    public float TurnSpeed;
    public float MaxTurnSpeed;
    public float TurningStopTime = 1;
    public float MidairTurnSpeed;

    [Space(10)]
    public float GravityScale;

    public static float global_gravity = -9.81f;

    // Private variables
    protected Vector3 prev_move_input;
    protected bool is_grounded;
    protected Collider current_ground;

    protected List<Collider> solid_colliders = new List<Collider>();

    // Audio 

    protected float speed;
    protected float is_moving; //FMOD DOESNT TAKE BOOLEANS AND USES FLOATS INSTEAD.

    [SerializeField] FMODUnity.EventReference MovementSoundEvent;
    FMOD.Studio.EventInstance MovementSound;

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
        
        if (!MovementSoundEvent.IsNull)
        {
            MovementSound = FMODUnity.RuntimeManager.CreateInstance(MovementSoundEvent);
            FMODUnity.RuntimeManager.AttachInstanceToGameObject(MovementSound, gameObject, player.rb);
            MovementSound.start();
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

    public void SetSpeed()
    {
        if (player.rb != null)
        {
            Vector3 speedvec;
            speedvec = player.rb.linearVelocity;
            speedvec.y = speedvec.y * 0; // lol
            speed = speedvec.magnitude;
        }
            UpdateSound();
    }

    public void UpdateSound()
    {
        if (MovementSound.isValid())
        {
            float isground = is_grounded ? 1.0f : 0.0f;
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

    // If switching nodes results in the player clipping into the ground, push them out of the floor
    private void RemoveFromGround()
    {
        Bounds bounds = solid_colliders[0].bounds;
        bounds.center = transform.position;
        foreach (var col in solid_colliders)
        {
            bounds.Encapsulate(col.bounds);
        }

        // Maths might not be fully correct here but it works for now (will re-evaluate this later)
        RaycastHit[] intersect_check = Physics.RaycastAll(bounds.center + new Vector3(0, bounds.size.y / 2, 0), -Vector3.up);
        foreach (var hit in intersect_check)
        {
            if (hit.collider == current_ground)
            {
                player.rb.position += new Vector3(0, hit.distance / 4, 0);
            }
        }
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        RemoveFromGround();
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
        RaycastHit[] ground_check = Physics.SphereCastAll(ground_ray, player.col.size.x);

        is_grounded = false;
        current_ground = null;
        foreach (RaycastHit hit in ground_check)
        {
            if (hit.rigidbody != player.rb)
            {
                if (hit.distance <= player.col.size.y)
                {
                    current_ground = hit.collider;
                    is_grounded = true;
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Stores a cache of the movement diretion the player was previously moving in a frame before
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

    // ------------------------------------
    // Movement trigger functions
    //
    // These should be called in FixedUpdate()
    // ------------------------------------

    /// <summary>
    /// (UNUSED) Applies customisable gravity forces on the player
    /// </summary>
    public virtual void UpdateGravity()
    {
        if (!is_grounded)
        {
            //player.rb.AddForce(Vector3.up * global_gravity * GravityScale, ForceMode.Acceleration);
        }
    }

    /// <summary>
    /// Called whenever the player presses the directional buttons associated to that movement node
    /// </summary>
    /// <param name="input"> Current movement direction </param>
    public virtual void OnMove(Vector2 input) { }
}
