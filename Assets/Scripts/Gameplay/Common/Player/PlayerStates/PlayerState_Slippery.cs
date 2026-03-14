using UnityEngine;

public class PlayerState_Slippery : BasePlayerState
{
    // -----------------------------
    //
    // Player Status State - Causes the player to randomly spin out of conntrol when they are moving
    //
    // -----------------------------

    public float SlipSpinSpeed;

    private void Update()
    {
        // WIP - spin the player in a different direction depending on their target move direction (make sure its not TOO unwieldly)
        Vector3 dir = player.user.GameplayInput_Movement.x > 0 ? Vector3.up : Vector3.down;
        player.rb.AddTorque(dir * (player.rb.linearVelocity.sqrMagnitude * SlipSpinSpeed) * Time.deltaTime, ForceMode.Force);
    }
}
