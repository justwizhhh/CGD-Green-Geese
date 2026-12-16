using System.Collections;
using UnityEngine;

public class DudArmNode : BasePlayerAttackNode
{
    [SerializeField] private float chargeUpDuration;

    private AttachNodeManager.AttachPoint current_point;

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        current_point = pointAttachedTo;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        // This weapon can only be used on default spawned players, so it doesn't get picked up by other players in the arena
        base.OnNodeDetatch(pointDetachedFrom);
        if (attachPoint == AttachNodeManager.AttachPoint.Weapon0)
        {
            //gameObject.SetActive(false);
            Destroy(gameObject);
        }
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
        main_damage_trigger.doOnce = true;
        anim.SetBool("AttackOnSide", current_point != AttachNodeManager.AttachPoint.Weapon3);
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(chargeUpDuration);

        main_damage_trigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);

        main_damage_trigger.canAttack = false;
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);

        DeactivateCooldownMaterials();
        IsAttacking = false;
        main_damage_trigger.doOnce = false;
    }
}
