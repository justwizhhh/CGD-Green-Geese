using UnityEngine;
using System.Collections;

public class ShieldNode : BasePlayerAttackNode
{
    [SerializeField]
    Animator Inflate;
    [SerializeField]
    Animator Burst;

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

    public bool Popped = false;
    public bool Attacking = false;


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
        //Inflate Sound
        Inflate.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);
        //Deflate Sound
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
