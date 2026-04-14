using UnityEngine;

public class HealthExample : MonoBehaviour, IAttackReciever
{

    private float currentHealth = 0;
    public void TakeDamage(Attack attack)
    {
        currentHealth = currentHealth - attack.damage;
    }

    public void TakeKnockback(Attack attack, bool is_damage_dependent = false)
    {
        Debug.Log("Knockback registered!");
    }
}
