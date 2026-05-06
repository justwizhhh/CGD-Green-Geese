using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BasePlayerNode : MonoBehaviour
{
    // -----------------------------
    //
    // Base class for all types of node objects attached to the player
    // These are child objects of the main 'PlayerController' object
    //
    // -----------------------------

    private string PickupableLayer = "Pickable";

    public string NodeName;
    public Sprite NodeIconUI;
    public bool DetachBehind = true;
    public ParticleSystem CooldownRechargeParticles;
    public FMODUnity.EventReference F_CooldownRechargeEvent;

    [Space(10)]
    [HideInInspector] public float chargeStartTime;
    [HideInInspector] public float cooldownStartTime;

    protected bool attached = false;
    protected bool swing_activated = true;
    [HideInInspector] public bool charge_activated;
    protected bool cooldown_started;

    [HideInInspector] public bool selected;

    protected AttachNodeManager.AttachPoint nodeAttachPoint;
    protected PlayerController player;

    private NodeRigidbodyCache rb_cache;

    protected virtual void OnEnable()
    {
        player = GetComponentInParent<PlayerController>();

        if (player != null)
            OnNodeActive(nodeAttachPoint);
        else
            this.enabled = false;
    }

    protected virtual void OnDisable()
    {
        if (player && player.gameObject.activeInHierarchy)
        {
            transform.parent = null;
            //transform.localScale = Vector3.one;
            OnNodeDetatch(nodeAttachPoint);

            player = null;
        }
    }

    /// <summary>
    /// Returns the formal name of the current node, for UI display purposes for example
    /// </summary>
    public string GetNodeName()
    {
        return NodeName == null ? "ERROR" : NodeName;
    }

    /// <summary>
    /// Called when the node is attached and being used by the player
    /// </summary>
    /// <param name="pointAttachedTo"> Which part of the player robot this node has been ATTACHED TO </param>
    public virtual void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        player = GetComponentInParent<PlayerController>();

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb_cache.SetCachedValues(rb);
            Destroy(rb);
        }

        nodeAttachPoint = pointAttachedTo;

        attached = true;
        SetLayer(player.LayerNameCache);
    }

    /// <summary>
    /// Called when the node has been dropped on the floor, no longer controlled by the player
    /// </summary>
    /// <param name="pointDetachedFrom"> Which part of the player robot this node has been REMOVED FROM </param>
    public virtual void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        // Find the current gameplay scene and move the node to that active scene (out of GameplaySetup)
        if (gameObject.scene.buildIndex != -1)
        {
            // DEBUG - support for DebugGameplayController
            if (GameplayController.instance == null)
            {
                if (SceneManager.GetActiveScene().isLoaded)
                    SceneManager.MoveGameObjectToScene(gameObject, SceneManager.GetActiveScene());
            }
            else
            {
                if (GameplayController.GetCurrentScene().isLoaded)
                    SceneManager.MoveGameObjectToScene(gameObject, GameplayController.GetCurrentScene());
            }
        }

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
        }
        else
        {
            Rigidbody new_rb = gameObject.AddComponent<Rigidbody>();
            rb_cache.AssignCachedValuesToRigidbody(new_rb);
        }

        // Remove flashing effect material on the weapon if it somehow stays on while detached
        if (player != null)
        {
            List<MeshRenderer> meshes = GetComponentsInChildren<MeshRenderer>(true).ToList();
            foreach (var mesh in meshes)
            {
                List<Material> new_materials = mesh.materials.ToList();
                var flash_material = new_materials.Find(x => x.name.Contains(player.health.HitFlashMaterial.name));
                var invinc_material = new_materials.Find(x => x.name.Contains(player.health.InvincibilityMaterial.name));

                if (flash_material != null)
                    new_materials.Remove(flash_material);
                if (invinc_material != null)
                    new_materials.Remove(invinc_material);

                mesh.materials = new_materials.ToArray();
            }
        }

        attached = false;
        SetLayer(PickupableLayer);
    }

    public void PlayRechargeAnimation()
    {
        if (CooldownRechargeParticles != null && attached)
        {
            CooldownRechargeParticles.Play();
            if (!F_CooldownRechargeEvent.IsNull)
            {
                FMOD.Studio.EventInstance rechargeSound = FMODUnity.RuntimeManager.CreateInstance(F_CooldownRechargeEvent);
                rechargeSound.start();
            }
        }
    }

    private void SetLayer(string layer_name)
    {
        gameObject.layer = LayerMask.NameToLayer(layer_name);

        var children = GetComponentsInChildren<Transform>(true);
        foreach (var child in children)
        {
            if (child.gameObject.layer != LayerMask.NameToLayer(layer_name))
            {
                child.gameObject.layer = LayerMask.NameToLayer(layer_name);
            }
        }
    }
}
