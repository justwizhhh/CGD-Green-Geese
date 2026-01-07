using UnityEngine;

public class PlayerState_Stunned : BasePlayerState
{
    // -----------------------------
    //
    // Player Status State - Temporarily disables player input and stuns them
    //
    // -----------------------------

    public override void Activate()
    {
        base.Activate();
        player.IsActive = false;
    }

    public override void Deactivate()
    {
        base.Deactivate();
        player.IsActive = true;
    }
}
