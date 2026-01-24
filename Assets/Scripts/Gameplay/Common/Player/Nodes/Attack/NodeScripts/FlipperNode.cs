using System.Collections;
using UnityEngine;

public class FlipperNode : BasePlayerAttackNode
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
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(0.2f);
        ouchyTrigger.canAttack = true;
        IsAttacking = true;
        yield return new WaitForSeconds(attackDuration);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }
}
