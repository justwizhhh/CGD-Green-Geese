using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static float global_gravity = -9.81f;

    // Physics toggles
    public float MoveSpeed;
    public float MoveAcceleration;
    public float JumpForce;
    public float GravityScale;

    [Space(10)]
    public float CameraHorDistance;
    public float CameraVerDistance;
    public float CameraRotateSpeed;

    [Space(10)]
    public bool IsInCombat;
    public GameObject CombatCameraTarget;
    public float CombatRotateSpeed;

    private bool is_grounded;
    private CinemachineCamera topdown_camera;
    private CinemachineCamera combat_camera;

    // Input variables
    private Vector3 input_move;
    private Vector3 input_prev_move;

    // Component references
    private User user;
    private BoxCollider col;
    private Rigidbody rb;

    private void Awake()
    {
        user = GetComponentInParent<User>();
        col = GetComponent<BoxCollider>();
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        UpdateInputs();
        //UpdateCamera();
    }

    private void FixedUpdate()
    {
        UpdateMovement();
    }

    private void UpdateInputs()
    {
        // Movement input
        input_move = new Vector3(user.GameplayInput_Movement.x, 0, user.GameplayInput_Movement.y);

        if (input_move != Vector3.zero)
        {
            input_prev_move = input_move;
        }
    }

    private void UpdateCamera()
    {
        if (IsInCombat)
        {
            combat_camera.gameObject.SetActive(true);
            topdown_camera.gameObject.SetActive(false);
        }
        else
        {
            combat_camera.gameObject.SetActive(false);
            topdown_camera.gameObject.SetActive(true);
        }
    }

    private void UpdateMovement()
    {
        // Looking around
        if (IsInCombat)
        {
            Vector3 target_dir = (CombatCameraTarget.transform.position - rb.position);
            target_dir.y = 0f;

            Quaternion new_rotation = Quaternion.LookRotation(target_dir, Vector3.up);
            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation, new_rotation, CombatRotateSpeed * Time.fixedDeltaTime));
        }
        else
        {
            Quaternion new_rotation =
            Quaternion.Euler(0,
                Vector3.SignedAngle(Vector3.forward, input_prev_move, Vector3.up), 0);
            rb.MoveRotation(new_rotation);
        }

        // Horizontal movement
        if (input_move != Vector3.zero)
        {
            if (rb.linearVelocity.sqrMagnitude < MoveSpeed)
            {
                Vector3 move_dir;
                if (IsInCombat)
                {
                    move_dir = ((transform.right + (transform.forward * (input_move.x * 0.5f))) * input_move.x
                        + transform.forward * input_move.z);
                    rb.AddForce(move_dir * MoveAcceleration * Time.fixedDeltaTime, ForceMode.Acceleration);
                }
                else
                {
                    rb.AddForce(transform.forward * MoveAcceleration * Time.fixedDeltaTime, ForceMode.Acceleration);
                }
            }
        }

        // Vertical movement
        Ray ground_ray = new Ray(rb.position, -Vector3.up);
        RaycastHit[] ground_check = Physics.SphereCastAll(ground_ray, col.size.x);

        is_grounded = false;
        foreach (RaycastHit hit in ground_check)
        {
            if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Foreground"))
            {
                if (hit.distance <= col.size.y)
                {
                    is_grounded = true;
                    break;
                }
            }
        }

        if (user.GameplayInput_Jump && is_grounded)
        {
            rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            user.GameplayInput_Jump = false;
            is_grounded = false;
        }

        rb.AddForce(Vector3.up * GravityScale * global_gravity, ForceMode.Acceleration);
    }
}
