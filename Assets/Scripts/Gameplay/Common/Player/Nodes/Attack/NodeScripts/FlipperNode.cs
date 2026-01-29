using System.Collections;
using UnityEngine;

public class FlipperNode : BasePlayerAttackNode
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
        IsAttacking = true;
        main_damage_trigger.doOnce = true;
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(0.2f);
        main_damage_trigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        main_damage_trigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
        main_damage_trigger.doOnce = true;
    }
}
