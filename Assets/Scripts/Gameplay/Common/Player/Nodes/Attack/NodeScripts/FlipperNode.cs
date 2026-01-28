using System.Collections;
using UnityEngine;

public class FlipperNode : BasePlayerAttackNode
{
    [SerializeField] private float chargeUpDuration;
    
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
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(chargeUpDuration);
        main_damage_trigger.canAttack = true;
        IsAttacking = true;
        yield return new WaitForSeconds(attackDuration);
        main_damage_trigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
        main_damage_trigger.doOnce = true;
    }
}
