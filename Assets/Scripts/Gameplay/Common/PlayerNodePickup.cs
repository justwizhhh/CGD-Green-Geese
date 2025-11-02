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
        if (other.TryGetComponent<PlayerController>(out player))
        {
            // Hot-swap player movement node
            BasePlayerMovementNode movement;
            if (TryGetComponent<BasePlayerMovementNode>(out movement))
            {
                player.SwitchMovementNode(movement);
            }
            else
            {
                // Hot-swap player attack node
                BasePlayerAttackNode attack;
                if (TryGetComponent<BasePlayerAttackNode>(out attack))
                {
                    player.SwitchAttackNode(attack);
                }
                else
                {
                    // Hot-swap player brain node
                    BasePlayerBrainNode brain;
                    if (TryGetComponent<BasePlayerBrainNode>(out brain))
                    {
                        player.SwitchBrainNode(brain);
                    }
                }
            }
        }
    }
}
