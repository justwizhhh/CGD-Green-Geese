using System.Collections;
using UnityEngine;

public class SawNode : BasePlayerAttackNode
{
    [SerializeField]
    Animator AttackAnim;

    bool Attacking = false;

    [SerializeField]
    private DamageTrigger ouchyTrigger;

    private Collider[] colliders;
    
    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider>();
    }

    /*private void OnTriggerEnter(Collider other)
    {
        if (Attacking && other.GetComponentInParent<IAttackReciever>() != null)
        {
            //Code for dealing damage
            Attack attack = new Attack
            {
                damage = 4,
                owner = Owner.Player1,
                position = other.transform.position,
                direction = other.transform.forward
            };
            other.GetComponentInParent<IAttackReciever>().TakeDamage(attack);
            other.GetComponentInParent<IAttackReciever>().TakeKnockback(attack);
        }
    }
    */

    //move to base class
    public override void OnAttack(bool input)
    {
        //Add functionality for Weapon here
        if (input && !Attacking)
            StartCoroutine("AttackAction");        
    }

    IEnumerator AttackAction()
    {
        AttackAnim.SetBool("Attack", true);
        Attacking = true;
        ouchyTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        AttackAnim.SetBool("Attack", false);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        Attacking = false;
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
        AttackAnim.enabled = true;
        ColliderToggle(false);
    }
    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeDetatch(pointAttachedTo);
        AttackAnim.enabled = false;
        ColliderToggle(true);
    }
}
