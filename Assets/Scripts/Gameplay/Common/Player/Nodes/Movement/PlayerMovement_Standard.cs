using UnityEngine;

public class PlayerMovement_Standard : BasePlayerMovementNode
{
    [Space(10)]
    [Header("Standard Movement Settings")]

    [Range(0, 1)]
    [SerializeField] private float speedModifierWhileTurning = 0.8f;

    [Tooltip("Any value above 180 will always fail, effectively disabling it")]
    [Range(90, 190)]
    [SerializeField] private float reverseRotationAngle = 190;

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        player.rb.linearDamping = 1;
        player.rb.angularVelocity = Vector3.zero;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);
    }

    private Quaternion TankRotationFromInput(Vector2 input)
    {
        Vector3 dir = new Vector3(input.x, 0f, input.y).normalized;
        return Quaternion.LookRotation(dir, Vector3.up);
    }

    public override void OnMove(Vector2 input)
    {
        float force = !IsGrounded ? MidairMoveForce : MoveForce;
        float turn_speed = !IsGrounded ? MidairTurnSpeed : TurnSpeed;

        if (input.magnitude > 0.3f)
        {
            Quaternion targetRotation = TankRotationFromInput(input);

            // Get target angle, relative to the player's forward facing direction, ignoring pitch and roll (slope compatibility)
            float targetAngleDifference = Vector3.Angle(
                Vector3.ProjectOnPlane(
                    player.rb.rotation * Vector3.forward, Vector3.up).normalized,
                Vector3.ProjectOnPlane(
                    targetRotation * Vector3.forward, Vector3.up).normalized);

            if (targetAngleDifference > 3f && targetAngleDifference < reverseRotationAngle) // Allow for reverse / forward
            {
                // Calculate rotation direction
                Quaternion rot = Quaternion.Slerp(
                    Quaternion.identity, 
                    targetRotation * Quaternion.Inverse(player.rb.rotation), 1.0f);

                // Increase damping when approaching target angle
                float targetSlowDown = 1;
                if (targetAngleDifference < 10f)
                {
                    targetSlowDown = Mathf.Lerp(0, 1, targetAngleDifference / 20);
                }

                // Add turn speed
                player.rb.AddTorque(new Vector3(rot.x, rot.y, rot.z).normalized * turn_speed * targetSlowDown);

                // Add damping to avoid overshooting end target
                player.rb.AddTorque(-player.rb.angularVelocity * MaxTurnSpeed);

            }

            Vector3 forward = player.transform.forward * input.magnitude;

            if (targetAngleDifference > reverseRotationAngle)
                forward *= -1;

            if (player.rb.linearVelocity.sqrMagnitude < MaxMoveSpeed)
            {
                if (player.IsPlayerAbleToMove)
                {
                    float turningSpeedMod = 
                        Mathf.Lerp(1, speedModifierWhileTurning, Mathf.Clamp01((targetAngleDifference - 3) / 10));
                    player.rb.AddForce(
                        forward * force * turningSpeedMod,
                        ForceMode.Acceleration);
                }
            }
        }
        else
        {
            // Rotation
            Vector3 angularVelocity = player.rb.angularVelocity;
            if (angularVelocity.sqrMagnitude > 0.5f)
            {
                // Add damping
                player.rb.AddTorque(-player.rb.angularVelocity * MaxTurnSpeed);
            }

            //Position
            if (!player.IsPlayerBeingPushed)
            {
                // Only apply opposition force if the player's velocity is NOT being externally changed (e.g. by a treadmill object)
                Vector3 velocity = player.rb.linearVelocity;
                if (new Vector3(velocity.x, 0, velocity.z).sqrMagnitude > 0.5f)
                {
                    if (player.IsPlayerAbleToMove)
                    {
                        Vector3 oppositeForce = (velocity * -1) * DecelerationTime * Time.fixedDeltaTime;
                        player.rb.AddForce(
                            new Vector3(oppositeForce.x, 0, oppositeForce.z), ForceMode.Acceleration);
                    }
                }
            }
        }
    }
}
