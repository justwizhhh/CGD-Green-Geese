using UnityEngine;

public class PlayerNodePickup : MonoBehaviour
{
    public float PickUpDelayTime;
    
    private BasePlayerNode node;
    private Collider col;

    private void Awake()
    {
        node = GetComponent<BasePlayerNode>();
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
