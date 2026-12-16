using UnityEngine;

public class PlayerNodePickup : MonoBehaviour
{
    public float PickUpDelayTime;
    
    private BasePlayerNode node;
    [SerializeField] private Collider triggerCol;

    private void Awake()
    {
        node = GetComponent<BasePlayerNode>();
    }

    private void OnEnable()
    {
        triggerCol.enabled = false;
        Invoke("EnableCollider", PickUpDelayTime);
    }

    private void EnableCollider()
    {
        triggerCol.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player;
        if (other.TryGetComponent(out player))
        {
            // Hot-swap player movement node
            BasePlayerMovementNode movement;
            if (TryGetComponent(out movement))
            {
                player.SwitchMovementNode(movement);
            }
            else
            {
                // Hot-swap player attack node
                BasePlayerAttackNode attack;
                if (TryGetComponent(out attack))
                {
                    player.SwitchAttackNode(attack);
                }
            }
        }
    }
}
