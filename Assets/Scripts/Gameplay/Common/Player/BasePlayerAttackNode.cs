using UnityEngine;

public class BasePlayerAttackNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for attack node objects attached to the player
    //
    // -----------------------------

    public bool IsAttacking = false;

    [HideInInspector]
    public DamageTrigger[] damage_triggers;

    [HideInInspector]
    public NodeOffsetData[] internalNodeOffsets = new NodeOffsetData[4];

    protected AttachNodeManager.AttachPoint attachPoint;
    protected Collider[] colliders;
    protected Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public NodeOffsetData GetNodeOffsetData(AttachNodeManager.AttachPoint point) 
    {
        return internalNodeOffsets[(int)point];
    }
    public void SetNodeOffsetData(AttachNodeManager.AttachPoint point, NodeOffsetData data)
    {
        internalNodeOffsets[(int)point] = data;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        RefreshTriggers();
    }
    
    public void AssignOwner(Owner owner) 
    {
        ITeamReciever[] teams = GetComponentsInChildren<ITeamReciever>();
        foreach(ITeamReciever team in teams) 
        {
            team.OwnerChange(owner);
        }
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.excludeLayers += LayerMask.GetMask("Foreground");
        }

        attachPoint = pointAttachedTo;
        base.OnNodeActive(pointAttachedTo);
        OnAttackNodeActive();
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.excludeLayers -= LayerMask.GetMask("Foreground");
        }

        foreach (DamageTrigger trigger in damage_triggers)
        {
            trigger.canAttack = false;
        }

        attachPoint = 0;
        base.OnNodeDetatch(pointDetachedFrom);
    }

    public void RefreshTriggers()
    {
        damage_triggers = GetComponentsInChildren<DamageTrigger>();
    }

    // ------------------------------------
    // Movement trigger functions
    //
    // These should be called in FixedUpdate()
    // ------------------------------------

    /// <summary>
    /// Called when the weapon node has been attached to the player
    /// </summary>
    /// <param name="input"> Current input state </param>
    public virtual void OnAttackNodeActive() { }

    /// <summary>
    /// Called whenever the player presses the face button associated to that weapon node
    /// </summary>
    /// <param name="input"> Current input state </param>
    public virtual void OnAttack(bool input) { }

    public virtual void UpdateInput(bool input) { }
}
