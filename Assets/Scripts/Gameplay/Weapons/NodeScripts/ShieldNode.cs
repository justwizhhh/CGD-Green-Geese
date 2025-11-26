using UnityEngine;
using System.Collections;

public class ShieldNode : BasePlayerAttackNode
{
    [SerializeField]
    Animator Inflate;

   // [SerializeField]
   // private DamageTrigger ouchyTrigger;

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
    public override void OnAttack(bool input)
    {
        if (input && !Attacking)
            StartCoroutine("AttackWait");
    }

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
}
