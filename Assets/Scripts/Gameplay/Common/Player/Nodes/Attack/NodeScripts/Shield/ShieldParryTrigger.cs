using UnityEngine;

public class ShieldParryTrigger : MonoBehaviour
{
    private ShieldNode shield;
    
    private void Awake()
    {
        shield = GetComponentInParent<ShieldNode>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (shield.IsAttacking)
        {
            // Check if the collision is with a weapon that belongs to another player
            if (other.GetComponentInParent<PlayerController>() != GetComponentInParent<PlayerController>())
            {
                // Check if the current weapon is actually in attacking state
                BasePlayerAttackNode weapon = null;
                other.TryGetComponent<BasePlayerAttackNode>(out weapon);
                if (weapon != null)
                {
                    if (weapon.IsAttacking)
                    {
                        // Enable knockback area
                        Debug.Log(other.name);
                        shield.IsPopped = true;
                        shield.Burst();
                    }
                }
            }
        }
    }
}
