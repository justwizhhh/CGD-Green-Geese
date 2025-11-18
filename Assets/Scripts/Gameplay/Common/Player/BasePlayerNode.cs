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

    public DescriptionData nodeData;
    protected PlayerController player;

    private void OnEnable()
    {
        player = GetComponentInParent<PlayerController>();

        if (player != null)
            OnNodeActive();
        else
            this.enabled = false;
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
        //Check if in any gameplay scene and move to active scene
        if (gameObject.scene.buildIndex != -1)
        {
            SceneManager.MoveGameObjectToScene(gameObject, GameplayController.GetCurrentScene());
        }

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
