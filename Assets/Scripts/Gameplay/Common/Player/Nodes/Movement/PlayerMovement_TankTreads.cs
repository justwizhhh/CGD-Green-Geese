using UnityEngine;

public class PlayerMovement_TankTreads : BasePlayerMovementNode
{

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

    


    private void Update()
    {
        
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
                //Calculate rotation direction god I hate quaternions so much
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

            // TO DO ADD BACKWARDS CABALITIES WHEN INPUT PERFECTLY BACKWARD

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

    /*
    [SerializeField] private bool disallowMultiMovement = false;
    [SerializeField] private float zeroband = 0.8f;

    private Vector2 DpaderiseInput(Vector2 input)
    {
        if (input.x < -zeroband)
            input.x = -1;
        else if (input.x > +zeroband)
            input.x = +1;
        else
            input.x = 0;

        if (input.y < -zeroband)
            input.y = -1;
        else if (input.y > +zeroband)
            input.y = +1;
        else
            input.y = 0;

        return input;
    }


    private void OldMovement(Vector2 input) 
    {
        input = DpaderiseInput(input);

        // Forwards and backwards movement
        if (input.y != 0)
        {
            if (player.rb.linearVelocity.sqrMagnitude < MaxMoveSpeed)
            {
                player.rb.AddForce(
                    player.transform.forward * MoveForce * input.y * Time.fixedDeltaTime,
                    ForceMode.Acceleration);
            }
        }
        else
        {
            Vector3 vel = player.rb.linearVelocity;
            if (new Vector3(vel.x, 0, vel.z).sqrMagnitude > 0)
            {
                Vector3 oppositeForce = (vel * -1) * DecelerationTime * Time.fixedDeltaTime;

                player.rb.AddForce(new Vector3(oppositeForce.x, 0, oppositeForce.z), ForceMode.Acceleration);
            }
        }


        // Turning left and right
        if (input.x != 0 && !(disallowMultiMovement && input.y != 0))
        {
            if (player.rb.angularVelocity.sqrMagnitude < MaxTurnSpeed)
            {
                player.rb.AddTorque(transform.up * TurnSpeed * Time.fixedDeltaTime * input.x, ForceMode.Force);
            }

            //Quaternion new_rotation = Quaternion.Euler(0f, MaxTurnSpeed * input.x * Time.fixedDeltaTime, 0f);
            //player.rb.MoveRotation(player.rb.rotation * new_rotation);
        }
        else
        {
            float torque = player.rb.angularVelocity.y;
            if (torque > 0)
            {
                float oppositeTorque = (torque * -1) * TurningStopTime * Time.fixedDeltaTime;

                //player.rb.AddTorque(new Vector3(0, oppositeTorque, 0), ForceMode.Force);
            }
        }
    }*/
}
