using UnityEngine;

public class PlayerState_Zapped : BasePlayerState
{
    // -----------------------------
    //
    // Player Status State - Temporarily disables player input and knocks them awway for a short period of time
    //
    // -----------------------------

    public float KnockbackForce;

    public override void Activate(float duration_time)
    {
        base.Activate(duration_time);
        player.rb.AddForce(-transform.forward * KnockbackForce, ForceMode.Impulse);
        player.IsActive = false;
    }

    public override void Deactivate()
    {
        base.Deactivate();
        player.IsActive = true;
    }
}
