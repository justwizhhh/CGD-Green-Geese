using System.Collections;
using UnityEngine;

public class AxeNode : BasePlayerAttackNode
{
    [SerializeField]
    Animator AttackAnim;

    bool Attacking = false;
    int Side = 1;

    [SerializeField]
    private DamageTrigger damageTrigger;

    private Collider[] colliders;

    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Attacking && other.GetComponentInParent<IAttackReciever>() != null)
        {
            //Code for dealing damage
            Attack attack = new Attack
            {
                damage = 12,
                knockback = 12,
                owner = Owner.Player1,
                position = other.transform.position,
                direction = other.transform.forward
            };
            other.GetComponentInParent<IAttackReciever>().TakeDamage(attack);
            other.GetComponentInParent<IAttackReciever>().TakeKnockback(attack, false);
        }
    }

    public override void OnAttack(bool input)
    {
        //Add functionality for Weapon here
        if (input && !Attacking)
            StartCoroutine("AttackAction");
    }

    IEnumerator AttackAction()
    {
        // Swing either left or right
        Side = Side == 1 ? -1 : 1;
        AttackAnim.SetInteger("Side", Side);
        AttackAnim.SetTrigger("Attack");
        Attacking = true;
        damageTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        damageTrigger.canAttack = false;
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
        AttackAnim.enabled = true;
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
                Side = Random.Range(-1, 1);
                break;
        }
        StartCoroutine("AttackAction");
        ColliderToggle(false);

        base.OnNodeActive(pointAttachedTo);
    }
    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        StopAllCoroutines();
        //AttackAnim.SetTrigger("Reset");
        AttackAnim.enabled = false;
        ColliderToggle(true);

        base.OnNodeDetatch(pointAttachedTo);
    }
}
