using UnityEngine;

public class PlayerMovement_Standard : BasePlayerMovementNode
{
    [Space(10)]
    [Header("Standard Movement Settings")]

    [Range(0, 1)]
    [SerializeField] private float speedModifierWhileTurning = 0.8f;

    [Tooltip("Any value above 180 will always fail effectively disabling it")]
    [Range(90, 190)]
    [SerializeField] private float reverseRotationAngle = 190;

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        player.rb.linearDamping = 1;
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
        float force = !is_grounded ? MidairMoveForce : MoveForce;
        float turn_speed = !is_grounded ? MidairTurnSpeed : TurnSpeed;

        if (input.magnitude > 0.3f)
        {
            Quaternion targetTankRotation = TankRotationFromInput(input);

            float targetAngleDifference = Quaternion.Angle(player.rb.rotation, targetTankRotation);

            if (targetAngleDifference > 3f && targetAngleDifference < reverseRotationAngle) // Allow for reverse / forward
            {
                // Calculate rotation direction
                Quaternion rot = Quaternion.Slerp(Quaternion.identity, targetTankRotation * Quaternion.Inverse(player.rb.rotation), 1.0f);

                // Increase damping when approaching target angle
                float targetSlowDown = 1;
                if (targetAngleDifference < 10f)
                {
                    targetSlowDown = Mathf.Lerp(0, 1, targetAngleDifference / 20);
                }

                //Add turn speed
                player.rb.AddTorque(new Vector3(rot.x, rot.y, rot.z).normalized * turn_speed * targetSlowDown);


                //Add damping to avoid overshooting end target

                player.rb.AddTorque(-player.rb.angularVelocity * MaxTurnSpeed);

            }

            Vector3 forward = player.transform.forward * input.magnitude;

            if (targetAngleDifference > reverseRotationAngle)
                forward *= -1;

            if (player.rb.linearVelocity.sqrMagnitude < MaxMoveSpeed)
            {
                float turningSpeedMod = Mathf.Lerp(1, speedModifierWhileTurning, Mathf.Clamp01((targetAngleDifference - 3) / 10));

                player.rb.AddForce(
                    forward * force * turningSpeedMod,
                    ForceMode.Acceleration);
            }
        }
        else
        {
            //Rotation
            Vector3 angularVelocity = player.rb.angularVelocity;
            if (angularVelocity.sqrMagnitude > 0.5f)
            {
                //Add damping
                player.rb.AddTorque(-player.rb.angularVelocity * MaxTurnSpeed);
            }

            //Position
            Vector3 velocity = player.rb.linearVelocity;
            if (new Vector3(velocity.x, 0, velocity.z).sqrMagnitude > 0.5f)
            {
                Vector3 oppositeForce = (velocity * -1) * DecelerationTime * Time.fixedDeltaTime;

                player.rb.AddForce(new Vector3(oppositeForce.x, 0, oppositeForce.z), ForceMode.Acceleration);
            }
        }
    }
}
