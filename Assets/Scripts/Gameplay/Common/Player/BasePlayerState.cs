using UnityEngine;

public class BasePlayerState : MonoBehaviour
{
    // -----------------------------
    //
    // Base class for a 'state' object that will be attached to the player, and will trigger status effect on said player
    //
    // -----------------------------

    public bool IsEffectStackable;
    [Space]

    protected PlayerController player;
    protected float timer;

    /// <summary>
    /// Called when the player state has just been attached to the player
    /// </summary>
    public virtual void Activate(float duration_time) 
    {
        player = GetComponentInParent<PlayerController>();
        timer = duration_time;
    }

    public virtual void StackExistingEffect(float additional_time)
    {
        timer += additional_time;
    }

    public virtual void Update()
    {
        if (player != null)
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
            }
            else
            {
                player.RemovePlayerState(this);
            }
        }
    }

    /// <summary>
    /// Called right before the player state is about to end or manually get removed from the player
    /// </summary>
    public virtual void Deactivate() { }
}
