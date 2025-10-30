using UnityEngine;

public class PlayerBrain_Test : BasePlayerBrainNode
{
    // -----------------------------
    //
    // Brain mechanics and controls for the player object
    //
    // TEST - This also does nothing.
    //
    // -----------------------------

    public override void OnInteract(bool input)
    {
        if (input)
        {
            Debug.Log("Player is INTERACTING!");
        }
    }
}
