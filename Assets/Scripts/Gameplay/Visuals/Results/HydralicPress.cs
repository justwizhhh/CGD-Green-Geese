using UnityEngine;

public class HydralicPress : MonoBehaviour
{
    [Header("AUDIO")]

    [SerializeField] private FMODUnity.EventReference startMovingSFX;
    [SerializeField] private FMODUnity.EventReference crushSFX;


    [Range(0, 5)]
    [SerializeField] private float verticalMovement;

    [Header("Only going down. Restarts timer going up")]
    [SerializeField] private float animationTime = 1;

    private float startingHeight;
    PlayerHealth player;
    private float crushTimer = 0;
    private bool reverse = false;
    private FMOD.Studio.EventInstance instance;

    private void OnEnable()
    {
        startingHeight = transform.localPosition.y;
        crushTimer = 0;
        reverse = false;

        if (!startMovingSFX.IsNull)
        {
            instance = FMODUnity.RuntimeManager.CreateInstance(startMovingSFX);
            instance.setParameterByName("Reverse", 0);
            instance.start();
            instance.release();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        player = other.gameObject.GetComponentInParent<PlayerHealth>();
        
    }


    private void Update()
    {
        crushTimer += Time.deltaTime;

        if (reverse)
        {
            transform.localPosition = new Vector3(transform.localPosition.x,
                Mathf.Lerp(startingHeight - verticalMovement, startingHeight, Mathf.Log(crushTimer, animationTime)),
                transform.localPosition.z);
        }
        else 
        {
            transform.localPosition = new Vector3(transform.localPosition.x,
                Mathf.Lerp(startingHeight, startingHeight - verticalMovement, Mathf.Log(crushTimer, animationTime)),
                transform.localPosition.z);
        }

        if (crushTimer > animationTime) 
        {
            Compress();
            Reverse();
        }
    }

    private void Reverse()
    {
        crushTimer = 0;

        if (reverse) // If already reversed
        {
            this.enabled = false;
        }

        if (!startMovingSFX.IsNull)
        {
            instance.setParameterByName("Reverse", 1);
        }

        reverse = true;
    }

    private void Compress() 
    {
        if (reverse || player == null) 
        {
            return;
        }
        player.transform.localScale = new Vector3(1, 0.1f, 1);

        // Reduce the player's movemement node's collider in order to properly flatten them
        foreach (Collider col in player.controller.nodeManager._movement_node.GetComponentsInChildren<CapsuleCollider>())
        {
            col.gameObject.transform.localScale = Vector3.one * 0.1f;
        }

        if (!crushSFX.IsNull)
            FMODUnity.RuntimeManager.PlayOneShot(crushSFX);
    }

    private void OnDestroy()
    {
        //Assumes player is a normal scale
        if (player != null)
            player.transform.localScale = Vector3.one;
    }
}
