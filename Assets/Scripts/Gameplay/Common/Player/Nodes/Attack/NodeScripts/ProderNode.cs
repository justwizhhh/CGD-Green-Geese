using System.Collections;
using UnityEngine;

public class ProderNode : BasePlayerAttackNode
{
    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
        {
            StartCoroutine("AttackAction");
        }
    }

    IEnumerator AttackAction()
    {
        main_damage_trigger.doOnce = true;
        main_damage_trigger.canAttack = true;
        IsAttacking = true;
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(attackDuration);
        IsAttacking = false;
        main_damage_trigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        main_damage_trigger.canAttack = true;
    }
}
