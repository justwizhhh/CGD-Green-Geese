using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AxeNode : BasePlayerAttackNode
{
    [SerializeField] private float chargeTime;

    [SerializeField]
    private DamageTrigger damageTrigger;

    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    private bool charge_activated;
    private float current_charge_timer;
    private bool swing_start_activated;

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

    public override void OnAttack(bool input)
    {
        base.OnAttack(input);
        charge_activated = input;

        if (input)
            enabled = true;
    }

    private void Update()
    {
        if (!charge_activated)
        {
            if (current_charge_timer > 0)
                current_charge_timer -= Time.deltaTime;

            if (current_charge_timer >= chargeTime)
            {
                StartCoroutine("AttackAction");
                charge_activated = false;
                current_charge_timer = 0;
            }

            anim.SetBool("IsSwinging", false);
            swing_start_activated = false;
        }
        else
        {
            current_charge_timer += Time.deltaTime;

            if (!swing_start_activated)
            {
                anim.SetBool("IsSwinging", true);
                swing_start_activated = true;
            }
        }
    }

    IEnumerator AttackAction()
    {
        // Swing either left or right
        anim.SetTrigger("EndSwing");
        IsAttacking = true;
        damageTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        damageTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        enabled = false;
        StopAllCoroutines();

        charge_activated = false;
        current_charge_timer = 0;
        anim.SetTrigger("Reset");
        anim.enabled = false;
        IsAttacking = false;

        ColliderToggle(true);
        base.OnNodeDetatch(pointAttachedTo);
    }
}
