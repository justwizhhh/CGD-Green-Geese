using UnityEngine;

public class HealthExample : MonoBehaviour, IAttackReciever
{

    private float currentHealth = 0;
    public void TakeDamage(IAttackReciever.Attack attack)
    {
        currentHealth = currentHealth - attack.damage;
    }
}
