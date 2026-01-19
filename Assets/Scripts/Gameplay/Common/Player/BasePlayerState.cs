using UnityEngine;

public class BasePlayerState : MonoBehaviour
{
    // -----------------------------
    //
    // Base class for a 'state' object that will be attached to the player, and will trigger status effect on said player
    //
    // -----------------------------

    protected PlayerController player;

    /// <summary>
    /// Called when the player state has just been attached to the player
    /// </summary>
    public virtual void Activate() 
    {
        player = GetComponentInParent<PlayerController>();
    }

    /// <summary>
    /// Called right before the player state is about to end or manually get removed from the player
    /// </summary>
    public virtual void Deactivate() { }
}
