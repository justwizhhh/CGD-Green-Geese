using System.Collections;
using UnityEngine;

public class SawNode : BasePlayerAttackNode
{
    [Space(10)]
    public float AttackSwingSpeed;
    public float AttackSwingScale;
    public float AttackTransitionSpeed;

    private bool is_swinging;
    private Vector3 scale_cache;
    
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
        // Swing either left or right
        IsAttacking = true;
        is_swinging = true;
        anim.SetFloat("SwingSpeed", AttackSwingSpeed);
        yield return new WaitForSeconds(attackDuration);

        is_swinging = false;
        ActivateCooldownMaterials();
        anim.SetFloat("SwingSpeed", 1);
        yield return new WaitForSeconds(coolDownDuration);

        DeactivateCooldownMaterials();
        IsAttacking = false;
    }

    private void Update()
    {
        if (is_swinging)
        {
            transform.localScale = Vector3.MoveTowards(
                transform.localScale, 
                Vector3.one * AttackSwingScale, 
                AttackTransitionSpeed * Time.deltaTime);
        }
        else
        {
            if (transform.localScale != scale_cache)
            {
                transform.localScale = Vector3.MoveTowards(
                    transform.localScale,
                    scale_cache,
                    AttackTransitionSpeed * Time.deltaTime);
            }
        }
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        enabled = true;

        is_swinging = false;
        anim.SetFloat("SwingSpeed", 1);
        main_damage_trigger.canAttack = true;
        main_damage_trigger.doOnce = false;

        scale_cache = transform.localScale;
        anim.SetBool("Active", true);
    }
    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeDetatch(pointAttachedTo);

        is_swinging = false;
        main_damage_trigger.canAttack = false;
        anim.SetBool("Active", false);

        if (scale_cache != Vector3.zero)
        {
            transform.localScale = scale_cache;
        }
        else
        {
            transform.localScale = Vector3.one * 2;
        }

        enabled = false;
    }
}
