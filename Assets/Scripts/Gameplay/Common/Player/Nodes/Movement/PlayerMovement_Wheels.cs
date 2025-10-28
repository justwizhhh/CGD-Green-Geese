using UnityEngine;

public class PlayerMovement_Wheels : BasePlayerMovementNode
{
    // -----------------------------
    //
    // Movement controls for the player object
    //
    // TANK TREADS - Slow but compact tank-style controls
    //
    // -----------------------------

    private float turn_direction;

    public override void OnMove(Vector2 input)
    {
        // Forwards and backwards
        if (input.y != 0)
        {
            if (player.rb.linearVelocity.sqrMagnitude < MaxMoveSpeed)
            {
                player.rb.AddForce(
                    player.transform.forward * MoveForce * input.y * Time.fixedDeltaTime, 
                    ForceMode.Acceleration);
            }
        }

        // Turning left and right
        float current_turn_speed = TurnSpeed * Time.fixedDeltaTime;
        if (input.x != 0)
        {
            turn_direction = Mathf.Clamp(turn_direction + current_turn_speed * input.x, -1, 1);
        }
        else
        {
            if (turn_direction <= current_turn_speed && turn_direction >= -current_turn_speed)
            {
                turn_direction = 0;
            }
            else
            {
                turn_direction -= current_turn_speed * Mathf.Sign(turn_direction);
            }
        }

        Quaternion new_rotation = Quaternion.Euler(0f, MaxTurnSpeed * turn_direction * Time.fixedDeltaTime, 0f);
        player.rb.MoveRotation(player.rb.rotation * new_rotation);
    }
}
