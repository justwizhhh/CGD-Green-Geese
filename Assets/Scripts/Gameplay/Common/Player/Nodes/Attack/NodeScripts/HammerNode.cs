using System.Collections;
using UnityEngine;

public class HammerNode : BasePlayerAttackNode
{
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
            StartCoroutine("AttackWait");
        }
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;
        main_damage_trigger.canAttack = true;
        anim.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);

        main_damage_trigger.canAttack = false;
        anim.SetBool("Attack", false);
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);

        DeactivateCooldownMaterials();
        IsAttacking = false;
    }
}
