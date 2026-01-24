using System.Collections;
using UnityEngine;

public class ProderNode : BasePlayerAttackNode
{
    [SerializeField]
    private DamageTrigger ouchyTrigger;

    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
        {
            StartCoroutine("AttackAction");
        }
    }

    IEnumerator AttackAction()
    {
        ouchyTrigger.canAttack = true;
        IsAttacking = true;
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(attackDuration);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }
}
