using System.Collections;
using UnityEngine;

public class PopcornGun : BasePlayerAttackNode
{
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

    // Update is called once per frame
    void Update()
    {
        
    }

    /*private void OnTriggerEnter(Collider other)
    {
        if (Attacking && other.GetComponentInParent<IAttackReciever>() != null)
        {
            //Code for dealing damage
            Attack attack = new Attack
            {
                damage = attackDamage,
                owner = Owner.Player1,
                position = other.transform.position,
                direction = other.transform.forward
            };
            other.GetComponentInParent<IAttackReciever>().TakeDamage(attack);
        }
    }*/

    public override void OnAttack(bool input)
    {
        if (input && !Attacking)
            StartCoroutine("AttackWait");
    }


    IEnumerator AttackWait()
    {
        Debug.Log("Attacking Player");
        Attacking = true;
        ouchyTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        Attacking = false;
    }
}
