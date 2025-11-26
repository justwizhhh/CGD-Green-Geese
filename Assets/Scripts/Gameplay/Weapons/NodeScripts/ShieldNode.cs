using UnityEngine;
using System.Collections;

public class ShieldNode : BasePlayerAttackNode
{
    [SerializeField]
    Animator Inflate;
    [SerializeField]
    Animator Burst;

   // [SerializeField]
   // private DamageTrigger ouchyTrigger;

    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;
    [SerializeField]
    private GameObject knockbackArea;
    [SerializeField]
    private float burstDuration;
    [SerializeField]
    private float poppedDuration;

    bool Popped = false;
    bool Attacking = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    //If airbag is hit by an attack, "pop" the bag and begin knockback
    private void OnCollisionEnter(Collision other)
    {
        if (Attacking && other.collider.GetComponentInChildren<DamageTrigger>() != null)
        {
            Attacking = false;
            Popped = true;
            StartCoroutine("BurstWait");
        }
    }

    //Knockback all opponents in the windbox range
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInChildren<IAttackReciever>() != null) 
        {
            Attack attack = new Attack
            {
                knockback = 10,
                owner = Owner.Player1,
                position = other.transform.position,
                direction = other.transform.forward
            };
            other.GetComponentInChildren<IAttackReciever>().TakeKnockback(attack);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    //Begin inflation of airbag
    public override void OnAttack(bool input)
    {
        if (input && !Attacking && !Popped)
            StartCoroutine("AttackWait");
    }

    //Airbag inflation animation
    IEnumerator AttackWait()
    {
        Attacking = true;
        //ouchyTrigger.canAttack = true;
        Inflate.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);
        //ouchyTrigger.canAttack = false;
        Inflate.SetBool("Attack", false);
        yield return new WaitForSeconds(coolDownDuration);
        Attacking = false;
    }

    //Burst animation and enabling of windbox
    IEnumerator BurstWait()
    {
        knockbackArea.SetActive(true);
        Burst.SetBool("Pop", true);
        yield return new WaitForSeconds(burstDuration);
        knockbackArea.SetActive(false);
        Burst.SetBool("Pop", false);
        yield return new WaitForSeconds(poppedDuration);
    }
}
