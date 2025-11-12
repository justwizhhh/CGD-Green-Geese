using System.Collections;
using UnityEngine;
using UnityEngine.Windows;

public class HammerNode : BasePlayerAttackNode
{
    [SerializeField]
    Animator AttackAnim;

    [SerializeField]
    private DamageTrigger ouchyTrigger;

    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    bool Attacking = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void OnAttack(bool input)
    {
        if (input && !Attacking)
            StartCoroutine("AttackWait");
    }

    IEnumerator AttackWait()
    {
        Attacking = true;
        ouchyTrigger.canAttack = true;
        AttackAnim.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);
        ouchyTrigger.canAttack = false;
        AttackAnim.SetBool("Attack", false);
        yield return new WaitForSeconds(coolDownDuration);
        Attacking = false;
    }
}
