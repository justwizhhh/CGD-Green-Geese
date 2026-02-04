using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class ShieldNode : BasePlayerAttackNode
{
    [Space(10)]
    [SerializeField] private DamageTrigger knockbackArea;
    [SerializeField] private float burstDuration;
    [SerializeField] private float poppedDuration;

    public bool IsPopped = false;

    public override void Awake()
    {
        base.Awake();
    }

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
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);

        IsAttacking = false;
        if (!IsPopped)
        {
            DeactivateCooldownMaterials();
        }
        
    }

    public void Burst()
    {
        knockbackArea.gameObject.SetActive(true);
        knockbackArea.canAttack = true;
        StartCoroutine(BurstWait());

        StopCoroutine(AttackWait());
        IsAttacking = false;
    }

    //Burst animation and enabling of windbox
    IEnumerator BurstWait()
    {
        anim.SetBool("Pop", true);
        yield return new WaitForSeconds(burstDuration);

        knockbackArea.canAttack = false;
        knockbackArea.gameObject.SetActive(false);
        ActivateCooldownMaterials();
        anim.SetBool("Pop", false);
        yield return new WaitForSeconds(poppedDuration);

        IsPopped = false;
        DeactivateCooldownMaterials();
    }
}
