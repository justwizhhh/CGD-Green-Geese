using UnityEngine;

public class PlayerState_Zapped : BasePlayerState
{
    // -----------------------------
    //
    // WORK-IN-PROGRESS
    // CODE HAS BEEN MOVED TO "STUNNED" STATE, THIS WILL HOPEFULLY BE CHANGED TO SOMETHING ELSE LATER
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
