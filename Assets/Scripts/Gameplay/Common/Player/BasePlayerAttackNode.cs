using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BasePlayerAttackNode : BasePlayerNode
{
    // -----------------------------
    //
    // Base class for attack node objects attached to the player
    //
    // -----------------------------
    public bool IsAttacking = false;
    public float chargeDuration;
    public float attackDuration;
    public float coolDownDuration;

    [HideInInspector]
    public DamageTrigger[] damage_triggers;
    public DamageTrigger main_damage_trigger;

    [HideInInspector]
    public NodeOffsetData[] internalNodeOffsets = new NodeOffsetData[4];

    protected AttachNodeManager.AttachPoint attachPoint;
    protected Collider[] colliders;

    protected List<MeshRenderer> meshes = new List<MeshRenderer>();
    protected List<Material> mesh_materials = new List<Material>();
    protected Animator anim;


    public FMODUnity.EventReference F_WpnUseEvent;
    public FMODUnity.EventReference F_WpnCoolEvent;
    public FMODUnity.EventReference F_AmbienceEvent;
    FMOD.Studio.EventInstance F_Ambience;


    public virtual void Awake()
    {
        if (!F_AmbienceEvent.IsNull)
        {
            F_Ambience = FMODUnity.RuntimeManager.CreateInstance(F_AmbienceEvent);
        }

        foreach (MeshRenderer mesh in GetComponentsInChildren<MeshRenderer>())
        {
            meshes.Add(mesh);
            mesh_materials.Add(mesh.material);
        }

        anim = GetComponentInChildren<Animator>();
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        RefreshTriggers();
    }

    public NodeOffsetData GetNodeOffsetData(AttachNodeManager.AttachPoint point)
    {
        return internalNodeOffsets[(int)point];
    }
    public void SetNodeOffsetData(AttachNodeManager.AttachPoint point, NodeOffsetData data)
    {
        internalNodeOffsets[(int)point] = data;
    }

    public void AssignOwner(Owner owner) 
    {
        ITeamReciever[] teams = GetComponentsInChildren<ITeamReciever>();
        foreach(ITeamReciever team in teams) 
        {
            team.OwnerChange(owner);
        }
    }

    protected void ActivateCooldownMaterials()
    {
        for (int i = 0; i < meshes.Count; i++)
        {
            meshes[i].material = player.nodeManager.nodeCooldownMaterial;
        }

        cooldownStartTime = Time.timeSinceLevelLoad;
    }

    protected void DeactivateCooldownMaterials()
    {
        for (int i = 0; i < meshes.Count; i++)
        {
            meshes[i].material = mesh_materials[i];
        }

        cooldownStartTime = 0;
        PlayRechargeAnimation();
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        colliders = GetComponentsInChildren<Collider>();
        int foregroundMask = LayerMask.GetMask("Foreground");
        foreach (Collider col in colliders)
        {
            // These are bitwise operations to make every child collider ignore the "Foreground" layer. No I don't like them either
            col.excludeLayers |= foregroundMask;
            if (col.GetComponent<DamageTrigger>() == null)
            {
                col.isTrigger = true;
            }
        }

        attachPoint = pointAttachedTo;
        base.OnNodeActive(pointAttachedTo);

        F_Ambience.start();
        F_Ambience.setParameterByName("loop", 1.0f);

        RefreshTriggers();
        foreach (DamageTrigger trigger in damage_triggers)
        {
            trigger._Owner = player._owner;
        }

        IsAttacking = false;
        chargeStartTime = 0;
        charge_activated = false;
        cooldownStartTime = 0;

        if (anim != null)
        {
            anim.Rebind();
            anim.Update(0f);
        }
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        F_Ambience.setParameterByName("loop", 0.0f);
        
        if (colliders.Length == 0)
            colliders = GetComponentsInChildren<Collider>();
        int foregroundMask = LayerMask.GetMask("Foreground");
        foreach (Collider col in colliders)
        {
            col.excludeLayers &= ~foregroundMask;
            if (col.GetComponent<DamageTrigger>() == null 
                && col.GetComponent<BasePlayerAttackNode>() == null)
            {
                col.isTrigger = false;
            }
        }

        foreach (DamageTrigger trigger in damage_triggers)
        {
            trigger.canAttack = false;
        }

        attachPoint = 0;

        if (anim != null)
        {
            anim.Rebind();
            anim.Update(0f);
        }

        base.OnNodeDetatch(pointDetachedFrom);
        StopAllCoroutines();
        DeactivateCooldownMaterials();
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
    public virtual void OnAttack(bool input, bool updateChargeTime = true) 
    {
        if (charge_activated)
        {
            if (updateChargeTime)
                chargeStartTime = Time.timeSinceLevelLoad;
        }
        else if (!cooldown_started)
        {
            // use sound
            if (!F_WpnUseEvent.IsNull && swing_activated)
            {
                FMOD.Studio.EventInstance usesound = FMODUnity.RuntimeManager.CreateInstance(F_WpnUseEvent);
                usesound.start();
            }
            
            if (!F_WpnCoolEvent.IsNull)
            {
                FMOD.Studio.EventInstance coolsound = FMODUnity.RuntimeManager.CreateInstance(F_WpnCoolEvent);
                coolsound.start();
            }
        }
    }

    public virtual void UpdateInput(bool input) { }
}
