using System.Collections;
using UnityEngine;

public class ProderNode : BasePlayerAttackNode
{
    public override void OnAttack(bool input, bool updateChargeTime)
    {
        

        if (input && !IsAttacking)
        {
            base.OnAttack(input);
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
        main_damage_trigger.canAttack = false;
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);
        DeactivateCooldownMaterials();
        IsAttacking = false;
    }
}
