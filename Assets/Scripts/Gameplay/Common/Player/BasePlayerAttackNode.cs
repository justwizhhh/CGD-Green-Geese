using UnityEngine;
using System.Collections.Generic;

public class BasePlayerAttackNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for attack node objects attached to the player
    //
    // -----------------------------

    
    [HideInInspector]
    public DamageTrigger[] damage_triggers;

    [HideInInspector]
    public NodeOffsetData[] internalNodeOffsets = new NodeOffsetData[4];
    

    public NodeOffsetData GetNodeOffsetData(AttachNodeManager.AttachPoint point) 
    {
        return internalNodeOffsets[(int)point];
    }
    public void SetNodeOffsetData(AttachNodeManager.AttachPoint point, NodeOffsetData data)
    {
        internalNodeOffsets[(int)point] = data;
    }

    /// <summary>
    /// Called whenever the player presses the face button associated to that weapon node
    /// </summary>
    /// <param name="input"> Current input state </param>

    protected override void OnEnable()
    {
        base.OnEnable();
        RefreshTriggers();
    }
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

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        foreach (DamageTrigger trigger in damage_triggers)
        {
            trigger.canAttack = false;
        }

        base.OnNodeDetatch(pointDetachedFrom);
    }

        public void RefreshTriggers()
    {
        damage_triggers = GetComponentsInChildren<DamageTrigger>();
    }
}
