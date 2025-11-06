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

    private float turn_direction;

    public override void OnMove(Vector2 input)
    {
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
                Vector3 oppositeForce = (vel * -1) * Time.fixedDeltaTime;

                player.rb.linearVelocity = new Vector3(vel.x + oppositeForce.x, vel.y, vel.z + oppositeForce.z);
            }
        }

        // Turning left and right
        if (input.x != 0)
        {
            Quaternion new_rotation = Quaternion.Euler(0f, MaxTurnSpeed * input.x * Time.fixedDeltaTime, 0f);
            player.rb.MoveRotation(player.rb.rotation * new_rotation);
        }
    }
}
