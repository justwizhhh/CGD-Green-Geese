using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class HammerNode : BasePlayerAttackNode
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
        if (ouchyTrigger)
            ouchyTrigger.canAttack = true;
        anim.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);
        if (ouchyTrigger)
            ouchyTrigger.canAttack = false;
        anim.SetBool("Attack", false);
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }
}
