using UnityEngine;

public class SawNode : BasePlayerAttackNode
{
    [SerializeField]
    Animator AttackAnim;

    bool Attacking = false;

    private Collider[] colliders;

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
                damage = 5,
                owner = Owner.Player1,
                position = other.transform.position,
                direction = other.transform.forward
            };
            other.GetComponentInParent<IAttackReciever>().TakeDamage(attack);
        }
    }

    public override void OnAttack(bool input)
    {
        //Add functionality for Weapon here
        AttackAnim.SetBool("Attack", input);
        Attacking = input;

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

    public override void OnNodeActive()
    {
        base.OnNodeActive();
        AttackAnim.enabled = true;
        ColliderToggle(false);
    }
    public override void OnNodeDetatch()
    {
        base.OnNodeDetatch();
        AttackAnim.enabled = false;
        ColliderToggle(true);
    }
}
