using UnityEngine;

public class BasePlayerBrainNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for brain node objects attached to the player
    //
    // -----------------------------

    public virtual void OnInteract(bool input) { }
}
