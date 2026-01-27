using System.Collections;
using UnityEngine;

public class HammerNode : BasePlayerAttackNode
{
    [Space(10)]
    [SerializeField] private Collider handle_collider;

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        handle_collider.enabled = false;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);
        handle_collider.enabled = true;
    }

    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
            StartCoroutine("AttackWait");
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;
        main_damage_trigger.canAttack = true;
        anim.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);
        main_damage_trigger.canAttack = false;
        anim.SetBool("Attack", false);
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }
}
