using System.Collections;
using UnityEngine;

public class PlayerState_Slippery : BasePlayerState
{
    // -----------------------------
    //
    // Player Status State - Causes the player to randomly spin out of control when they are moving
    //
    // -----------------------------

    public float SlipSpinSpeed;

    public override void Activate(float duration_time)
    {
        base.Activate(duration_time);
        StartCoroutine(SlipUpdate());
        //GetComponentInChildren<ParticleSystem>().Play();
    }

    private IEnumerator SlipUpdate()
    {
        while (enabled)
        {
            // WIP - spin the player in a different direction depending on their target move direction
            // (make sure its not TOO unwieldly)
            Vector3 velocity = player.rb.linearVelocity;
            Vector3 ground_velocity = new Vector3(velocity.x, 0, velocity.z);
            Vector3 dir = player.user.GameplayInput_Movement.x > 0 || player.user.GameplayInput_Movement.y > 0
                ? Vector3.up : Vector3.down;

            player.rb.AddTorque(dir * (ground_velocity.sqrMagnitude * SlipSpinSpeed) * Time.deltaTime, ForceMode.Force);
            yield return new WaitForEndOfFrame();
        }
    }

    public override void Deactivate()
    {
        base.Deactivate();
        StopAllCoroutines();
    }
}
