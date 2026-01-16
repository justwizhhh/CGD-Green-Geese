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
    public virtual Transform WorldTransform
    {
        get
        {
            return transform;
        }
    }


    public string NodeName;
    [Space(10)]

    public bool attached = false;

    //public DescriptionData nodeData;
    protected AttachNodeManager.AttachPoint nodeAttachPoint;
    protected PlayerController player;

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
        attached = true;
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            Destroy(rb);
        }

        nodeAttachPoint = pointAttachedTo;
    }

    /// <summary>
    /// Called when the node has been dropped on the floor, no longer controlled by the player
    /// </summary>
    /// <param name="pointDetachedFrom"> Which part of the player robot this node has been REMOVED FROM </param>
    public virtual void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        attached = false;   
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
                SceneManager.MoveGameObjectToScene(gameObject, GameplayController.GetCurrentScene());
            }
        }
    }
}
