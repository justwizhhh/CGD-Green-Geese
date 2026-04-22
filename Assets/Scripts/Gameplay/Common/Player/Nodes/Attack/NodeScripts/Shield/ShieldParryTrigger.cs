using UnityEngine;

public class ShieldParryTrigger : MonoBehaviour
{
    private ShieldNode shield;
    
    private void Awake()
    {
        shield = GetComponentInParent<ShieldNode>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!shield.IsPopped)
        {
            // Check if the collision is with a weapon that belongs to another player
            if (other.GetComponentInParent<PlayerController>() != GetComponentInParent<PlayerController>())
            {
                // Check if the current weapon is actually in attacking state
                BasePlayerAttackNode weapon = other.GetComponent<BasePlayerAttackNode>();
                if (weapon == null)
                    weapon = other.GetComponentInParent<BasePlayerAttackNode>();

                if (weapon != null)
                {
                    if (weapon.IsAttacking && weapon.main_damage_trigger.Parryable)
                    {
                        // Enable knockback area
                        shield.IsPopped = true;
                        shield.Burst();
                    }
                }
            }
        }
    }
}
