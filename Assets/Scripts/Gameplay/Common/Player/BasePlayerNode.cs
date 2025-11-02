using System.Runtime.CompilerServices;
using UnityEngine;

public class BasePlayerNode : MonoBehaviour
{
    // -----------------------------
    //
    // Base class for all types of node objects attached to the player
    // These are child objects of the main 'PlayerController' object
    //
    // -----------------------------

    protected PlayerController player;
    protected PlayerNodePickup pick_up;

    private void Awake()
    {
        pick_up = GetComponent<PlayerNodePickup>();
    }

    private void OnEnable()
    {
        pick_up.enabled = false;
        player = GetComponentInParent<PlayerController>();

        OnNodeActive();
    }

    private void OnDisable()
    {
        if (player.gameObject.activeInHierarchy)
        {
            pick_up.enabled = true;
            player = null;

            transform.parent = null;
            transform.localScale = Vector3.one;
            OnNodeDetatch();
        }
    }

    public virtual void OnNodeActive() 
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) 
        {
            Destroy(rb);
        }
    }

    public virtual void OnNodeDetatch() 
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
        }
        else 
        {
            gameObject.AddComponent<Rigidbody>();
        }
    }
}
