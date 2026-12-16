using System.Collections;
using UnityEngine;

public class FlipperNode : BasePlayerAttackNode
{
    [SerializeField] private float chargeUpDuration;

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        anim.enabled = true;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);
        anim.enabled = false;
    }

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
        IsAttacking = true;
        main_damage_trigger.doOnce = true;
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(chargeUpDuration);

        main_damage_trigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);

        main_damage_trigger.canAttack = false;
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);

        DeactivateCooldownMaterials();
        IsAttacking = false;
        main_damage_trigger.doOnce = true;
    }
}
