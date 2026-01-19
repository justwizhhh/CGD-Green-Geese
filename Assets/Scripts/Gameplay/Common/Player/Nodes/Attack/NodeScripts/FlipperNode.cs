using System.Collections;
using UnityEngine;

public class FlipperNode : BasePlayerAttackNode
{
    private bool is_on_cooldown = false;

    [SerializeField]
    private DamageTrigger ouchyTrigger;

    [SerializeField]
    private float attackDuration;

    [SerializeField]
    private float attackDelay;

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
        if (input && !IsAttacking)
        {
            StartCoroutine("AttackAction");
        }
    }

    IEnumerator AttackAction()
    {
        ouchyTrigger.canAttack = true;
        IsAttacking = true;
        yield return new WaitForSeconds(0.1f);
        anim.SetTrigger("Attack");
        yield return new WaitForSeconds(attackDuration);
        ouchyTrigger.canAttack = false;
        yield return new WaitForSeconds(attackDelay);
        IsAttacking = false;
    }
}
