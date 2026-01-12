using UnityEngine;

public class FlamethrowerTrigger : MonoBehaviour
{
    private Flamethrower parent; 

    private void OnEnable()
    {
        parent = GetComponentInParent<Flamethrower>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // TODO - REWRITE THIS TO USE PARTICLE TRIGGERS!!!
        
        PlayerController player = null;
        other.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            player.AssignPlayerState(parent.fireStatePrefab, parent.fireStateDuration);
        }
    }
}
