using System.Collections;
using UnityEngine;

public class SawNode : BasePlayerAttackNode
{
    [SerializeField]
    private DamageTrigger ouchyTrigger;
    
    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    //move to base class
    public override void OnAttack(bool input)
    {
        //Add functionality for Weapon here
        if (input && !IsAttacking)
            StartCoroutine("AttackAction");        
    }

    IEnumerator AttackAction()
    {
        anim.SetBool("Attack", true);
        IsAttacking = true;
        ouchyTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        anim.SetBool("Attack", false);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }

    private void ColliderToggle(bool active)
    {
        foreach (Collider collider in colliders)
        {
            if (collider.isTrigger == false)
            {
                collider.enabled = active;
            }
        }
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        anim.enabled = true;
        ColliderToggle(false);
    }
    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeDetatch(pointAttachedTo);
        anim.enabled = false;
        ColliderToggle(true);
    }
}
