using UnityEngine;

public class PlayerMovement_TankTreads : BasePlayerMovementNode
{
    // -----------------------------
    //
    // Movement controls for the player object
    //
    // WHEELS - Fast but slippery cart-style controls
    //
    // -----------------------------

    [SerializeField] private bool disallowMultiMovement = false;
    [SerializeField] private float zeroband = 0.8f;

    private float turn_direction;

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

    public override void OnMove(Vector2 input)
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

                player.rb.AddTorque(new Vector3(0, oppositeTorque, 0), ForceMode.Acceleration);
            }
        }
    }
}
