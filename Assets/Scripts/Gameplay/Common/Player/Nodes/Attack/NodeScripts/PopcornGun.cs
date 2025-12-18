using System.Collections;
using UnityEngine;

public class PopcornGun : BasePlayerAttackNode
{
    [SerializeField]
    private DamageTrigger ouchyTrigger;

    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
            StartCoroutine("AttackWait");
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;
        ouchyTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
        ouchyTrigger.doOnce = true;
    }
}
