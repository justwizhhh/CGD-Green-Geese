using UnityEngine;

public class BasePlayerAttackNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for attack node objects attached to the player
    //
    // -----------------------------

    /// <summary>
    /// Called whenever the player presses the face button associated to that weapon node
    /// </summary>
    /// <param name="input"> Current input state </param>
    public virtual void OnAttack(bool input) { }

    public virtual void UpdateInput(bool input) { }

    public void AssignOwner(Owner owner) 
    {
        ITeamReciever[] teams = GetComponentsInChildren<ITeamReciever>();
        foreach(ITeamReciever team in teams) 
        {
            team.OwnerChange(owner);
        }
    }
}
