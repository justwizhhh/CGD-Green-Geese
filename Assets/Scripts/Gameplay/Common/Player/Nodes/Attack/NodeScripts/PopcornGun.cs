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

    public override void OnAttack(bool input)
    {
        if (input && !Attacking)
            StartCoroutine("AttackWait");
    }


    IEnumerator AttackWait()
    {
        
        Attacking = true;
        ouchyTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        Attacking = false;
        ouchyTrigger.doOnce = true;
    }
}
