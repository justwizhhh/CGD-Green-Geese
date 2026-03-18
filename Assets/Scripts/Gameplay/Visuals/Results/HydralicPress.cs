using UnityEngine;

public class HydralicPress : MonoBehaviour
{
    [Range(0, 5)]
    [SerializeField] private float verticalMovement;

    [Header("Only going down. Restarts timer going up")]
    [SerializeField] private float animationTime = 1;

    private float startingHeight;
    PlayerHealth player;
    private float crushTimer = 0;
    private bool reverse = false;

    private void OnEnable()
    {
        startingHeight = transform.localPosition.y;
        crushTimer = 0;
        reverse = false;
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

        reverse = true;
    }

    private void Compress() 
    {
        if (player == null) 
        {
            return;
        }
        player.transform.localScale = new Vector3(1, 0.1f, 1);
    }

    private void OnDestroy()
    {
        //Assumes player is a normal scale
        player.transform.localScale = Vector3.one;
    }
}
