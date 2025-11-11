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

    public DescriptionData nodeData;
    protected PlayerController player;

    private void OnEnable()
    {
        player = GetComponentInParent<PlayerController>();


        OnNodeActive();
    }

    private void OnDisable()
    {
        if (player && player.gameObject.activeInHierarchy)
        {
            player = null;

            transform.parent = null;
            //transform.localScale = Vector3.one;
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
