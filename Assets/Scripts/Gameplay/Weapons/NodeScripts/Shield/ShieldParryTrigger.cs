using UnityEngine;

public class ShieldParryTrigger : MonoBehaviour
{
    private ShieldNode shield;
    
    private void Awake()
    {
        shield = GetComponentInParent<ShieldNode>();
    }

    private void OnTriggerEnter(UnityEngine.Collider other)
    {
        if (shield.Attacking && other.GetComponentInParent<BasePlayerAttackNode>() != null)
        {
            //Pop Sound
            shield.Attacking = false;
            shield.Popped = true;
            shield.StartCoroutine("BurstWait");
        }
    }
}
