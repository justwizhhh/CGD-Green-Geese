using UnityEngine;

public class FlamethrowerTrigger : MonoBehaviour
{
    private Flamethrower flamethrower;
    private PlayerController owner_player;

    private void OnEnable()
    {
        flamethrower = GetComponentInParent<Flamethrower>();
    }

    public void GetOwnerPlayer()
    {
        owner_player = GetComponentInParent<PlayerController>();
    }

    private PlayerController GetPlayer(GameObject other)
    {
        PlayerController player = null;
        other.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            if (player != owner_player)
            {
                return player;
            }
        }
        return null;
    }

    private void OnParticleCollision(GameObject other)
    {
        Debug.Log("fire applied");
        
        if (other != null)
        {
            if (GetPlayer(other) != null)
            {
                GetPlayer(other).AssignPlayerState(
                    flamethrower.fireStatePrefab, 
                    flamethrower.fireStateDuration,
                    flamethrower.fireStateStackTime);
            }
        }
    }
}
