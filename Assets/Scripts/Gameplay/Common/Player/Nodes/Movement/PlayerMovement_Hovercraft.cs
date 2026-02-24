using UnityEngine;

public class PlayerMovement_Hovercraft : BasePlayerMovementNode
{
    public float newLinearDamping = 0.0f;
    public float hoverHeight = 0.15f;        //how many units above a surface the hovercraft will attempt to hover

    private float cacheLinearDamping = 1.0f;
    public bool testBool = true;
    private Quaternion RotationFromInput(Vector2 input)
    {
        Vector3 dir = new Vector3(input.x, 0f, input.y).normalized;
        return Quaternion.LookRotation(dir, Vector3.up);
    }


    private Quaternion TankRotationFromInput(Vector2 input)
    {
        Vector3 dir = new Vector3(input.x, 0f, input.y).normalized;
        return Quaternion.LookRotation(dir, Vector3.up);
    }

    public override void OnMove(Vector2 input)
    {
        if (input.magnitude > 0.3f)
        {
            Quaternion targetRotation = TankRotationFromInput(input);

            // Get target angle, relative to the player's forward facing direction, ignoring pitch and roll (slope compatibility)
            float targetAngleDifference = Vector3.Angle(
                Vector3.ProjectOnPlane(
                    player.rb.rotation * Vector3.forward, Vector3.up).normalized,
                Vector3.ProjectOnPlane(
                    targetRotation * Vector3.forward, Vector3.up).normalized);

            if (targetAngleDifference > 3f)
            {
                //Calculate rotation direction god I hate quaternions so much
                Quaternion rot = Quaternion.Slerp(Quaternion.identity, targetRotation * Quaternion.Inverse(player.rb.rotation), 1.0f);

                //Add turn speed
                player.rb.AddTorque(new Vector3(rot.x, rot.y, rot.z).normalized * TurnSpeed);

            }

            // TO DO ADD BACKWARDS CABALITIES WHEN INPUT PERFECTLY BACKWARD

            
            Vector3 forward = (Vector3.ProjectOnPlane(new Vector3(input.x, 0f, input.y), player.transform.up) * input.magnitude);

            if (player.rb.linearVelocity.sqrMagnitude < MaxMoveSpeed)
            {
                player.rb.AddForce(
                    forward * MoveForce,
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
        }

    }

    public override void UpdateGroundCheck()
    {
        base.UpdateGroundCheck();

        Ray ground_ray = new Ray(player.rb.position, -Vector3.up);
        RaycastHit[] ground_check = Physics.SphereCastAll(ground_ray, player.main_col.size.x);
        float ground_dist = 255f;

        foreach (RaycastHit hit in ground_check)
        {
            //find the closest raycast (distance to ground)
            
            if (hit.distance < ground_dist && hit.transform.gameObject.layer == LayerMask.NameToLayer("Foreground"))    
            {
                ground_dist = hit.distance;
                break;
            }
        }
        //Debug.Log(ground_dist);

        float grav_mod = Physics.gravity.y;

        //in theory, this applies a force pushing away from the ground that becomes equal to the effects of gravity at the specified hoverHeight
        Vector3 hoverForce = new Vector3(0, Mathf.Max((0.1f * grav_mod / Mathf.Pow(hoverHeight, 2)) * Mathf.Pow(ground_dist, 2) - 1.1f * grav_mod, 0.1f * grav_mod), 0);
        player.rb.AddForce(hoverForce, ForceMode.Acceleration);

        //when the player is near the ground, dampen vertical velocity a LOT so you don't bounce up and down a bunch
        if (ground_dist < 3 * hoverHeight)
        {
            player.rb.AddForce(new Vector3 (0, player.rb.linearVelocity.y * -0.9f, 0), ForceMode.Acceleration);
        }
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        cacheLinearDamping = player.rb.linearDamping;
        player.rb.linearDamping = 0.1f;
        player.rb.transform.position += new Vector3(0, hoverHeight, 0);
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        if (player != null)
        {
            player.rb.linearDamping = cacheLinearDamping;
        }

        base.OnNodeDetatch(pointDetachedFrom);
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
