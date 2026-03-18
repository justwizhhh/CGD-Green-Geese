using UnityEngine;

public class PlayerState_Muddy : BasePlayerState
{
    // -----------------------------
    //
    // Player Status State - Causes the player's speed to slow down and be capped at a max speed
    //
    // -----------------------------

    public float CappedMaxSpeed;
    public float CappedTurnSpeed;

    private Vector3 prev_velocity;
    private Vector3 prev_turn_velocity;

    public override void Update()
    {
        base.Update();
        
        if (player.rb.linearVelocity.sqrMagnitude >= CappedMaxSpeed)
        {
            player.rb.linearVelocity = prev_velocity;
        }

        if (player.rb.angularVelocity.sqrMagnitude >= CappedTurnSpeed)
        {
            player.rb.angularVelocity = prev_turn_velocity;
        }

        prev_velocity = player.rb.linearVelocity;
        prev_turn_velocity = player.rb.angularVelocity;
    }
}
