using UnityEngine;

public class PlayerAttack_Test : BasePlayerAttackNode
{
    // -----------------------------
    //
    // Attack controls for the player object
    //
    // TEST - This does nothing.
    //
    // -----------------------------

    public override void OnAttack(bool input)
    {
        if (input)
        {
            Debug.Log("Player is ATTACKING!");
        }
        else 
        {
            Debug.Log("Player stopped attacking");
        }
    }
}
