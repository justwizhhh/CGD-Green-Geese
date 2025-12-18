using UnityEngine;
using System.Collections;

public class ShieldNode : BasePlayerAttackNode
{
    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;
    [SerializeField]
    private DamageTrigger knockbackArea;
    [SerializeField]
    private float burstDuration;
    [SerializeField]
    private float poppedDuration;

    public bool IsPopped = false;

    //Begin inflation of airbag
    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking && !IsPopped)
            StartCoroutine("AttackWait");
    }

    //Airbag inflation animation
    IEnumerator AttackWait()
    {
        IsAttacking = true;
        //Inflate Sound
        anim.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);
        //Deflate Sound
        anim.SetBool("Attack", false);
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }

    public void Burst()
    {
        knockbackArea.canAttack = true;
        knockbackArea.doOnce = true;
        knockbackArea.gameObject.SetActive(true);
        StartCoroutine(BurstWait());
    }

    //Burst animation and enabling of windbox
    IEnumerator BurstWait()
    {
        anim.SetBool("Pop", true);
        yield return new WaitForSeconds(burstDuration);
        knockbackArea.canAttack = false;
        knockbackArea.gameObject.SetActive(false);
        anim.SetBool("Pop", false);
        yield return new WaitForSeconds(poppedDuration);
        IsPopped = false;
    }
}
