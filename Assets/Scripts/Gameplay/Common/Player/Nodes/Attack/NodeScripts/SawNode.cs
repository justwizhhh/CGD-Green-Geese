using System.Collections;
using UnityEngine;

public class SawNode : BasePlayerAttackNode
{
    private int Side = 1;

    //move to base class
    public override void OnAttack(bool input)
    {
        

        //Add functionality for Weapon here
        if (input && !IsAttacking)
        {
            base.OnAttack(input);
            StartCoroutine("AttackAction");
            
        }
       
    }

    IEnumerator AttackAction()
    {
        // Swing either left or right
        Side = Side == 1 ? -1 : 1;
        anim.SetInteger("AttackSide", Side);
        anim.SetTrigger("Attack");
        IsAttacking = true;
        main_damage_trigger.doOnce = true;
        main_damage_trigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        main_damage_trigger.canAttack = false;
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
        // Start with an attack straight away upon being attached
        switch (pointAttachedTo)
        {
            case AttachNodeManager.AttachPoint.Weapon1:
                Side = -1;
                break;
            case AttachNodeManager.AttachPoint.Weapon2:
                Side = 1;
                break;
            default:
                Side = -1;
                break;
        }
        StartCoroutine("AttackAction");

        ColliderToggle(false);
    }
    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeDetatch(pointAttachedTo);
        anim.enabled = false;

        ColliderToggle(true);
    }
}
