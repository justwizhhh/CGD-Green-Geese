using Unity.VisualScripting;
using UnityEngine;

public class BasePlayerAttackNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for attack node objects attached to the player
    //
    // -----------------------------

    public override Transform WorldTransform
    {
        get
        {
            return rb.transform;
        }
    }

    [HideInInspector]
    public bool IsAttacking = false;

    public ConfigureJointData jointData;
    
    [HideInInspector]
    public Rigidbody rb;

    [HideInInspector]
    public DamageTrigger[] damage_triggers;

    [HideInInspector]
    public NodeOffsetData[] internalNodeOffsets = new NodeOffsetData[4];

    [HideInInspector]
    public ConfigurableJoint physicsDriver;

    [SerializeField]
    private Transform controllerTarget;

    protected AttachNodeManager.AttachPoint attachPoint;
    protected Collider[] colliders;
    protected Animator anim; // REMOVE?

    public virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>(); // Gets any object on itself no need for duplicate GetComponent call

        rb = GetComponentInChildren<Rigidbody>();

        if (controllerTarget != null)
        {
            for (int i = controllerTarget.childCount - 1; i >= 0; i--)
            {
                controllerTarget.GetChild(i).SetParent(rb.transform);
            }
        }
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
    protected virtual void FixedUpdate()
    {
        if (controllerTarget)
        {
            physicsDriver.targetPosition = controllerTarget.transform.localPosition;
            physicsDriver.targetRotation = Quaternion.Inverse(controllerTarget.transform.localRotation);
        }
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

        rb.transform.localPosition = Vector3.zero;
        rb.transform.localRotation = Quaternion.identity;


        attachPoint = pointAttachedTo;
        base.OnNodeActive(pointAttachedTo);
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
    /// Called whenever the player presses the face button associated to that weapon node
    /// </summary>
    /// <param name="input"> Current input state </param>
    public virtual void OnAttack(bool input) { }

    public virtual void UpdateInput(bool input) { }
}
