using UnityEngine;

public class PickUpMovementNode : MonoBehaviour
{
    public float PickUpDelayTime;
    
    private BasePlayerMovementNode node;
    private Collider col;

    private void Awake()
    {
        node = GetComponent<BasePlayerMovementNode>();
        col = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        col.enabled = false;
        Invoke("EnableCollider", PickUpDelayTime);
    }

    private void EnableCollider()
    {
        col.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player;
        if (other.TryGetComponent<PlayerController>(out player))
        {
            player.SwitchMovementNode(node);
        }
    }
}
