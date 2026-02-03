using System.Collections;
using UnityEngine;

public class SawNode : BasePlayerAttackNode
{
    int Side = 1;

    [SerializeField]
    private DamageTrigger ouchyTrigger;
    
    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    [SerializeField]
    private ConfigurableJoint physicsBlade;

    [SerializeField]
    private Vector3 bladeTargetRotVelocity;

    
    public override void OnAttack(bool input)
    {
        //Add functionality for Weapon here
        if (input && !IsAttacking)
            StartCoroutine("AttackAction");        
    }

    IEnumerator AttackAction()
    {
        // Swing either left or right
        Side = Side == 1 ? -1 : 1;
        anim.SetInteger("AttackSide", Side);
        anim.SetTrigger("Attack");
        IsAttacking = true;
        yield return new WaitForSeconds(attackDuration);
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

        physicsBlade.targetAngularVelocity = bladeTargetRotVelocity;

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
        anim.SetInteger("AttackSide", Side);
    }
    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeDetatch(pointAttachedTo);
        anim.enabled = false;
        physicsBlade.targetAngularVelocity = Vector3.zero;
    }
}
