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

    public bool pick_up = true;
    protected PlayerController player;

    private void OnEnable()
    {
        player = GetComponentInParent<PlayerController>();
        pick_up = false;

        OnNodeActive();
    }

    private void OnDisable()
    {
        if (player.gameObject.activeInHierarchy)
        {
            pick_up = true;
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
