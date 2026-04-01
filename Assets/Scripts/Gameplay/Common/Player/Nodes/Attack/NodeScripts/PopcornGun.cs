using System.Collections;
using UnityEngine;

public class PopcornGun : BasePlayerAttackNode
{
    [Space(10)]
    [SerializeField] private float shootKickbackForce;

    [Space(10)]
    [SerializeField] private GameObject shootMesh;

    public override void Awake()
    {
        base.Awake();
    }

    public override void OnAttack(bool input, bool updateChargeTime)
    {
        if (input && !IsAttacking)
        {
            base.OnAttack(input);
            StartCoroutine("AttackWait");
        }
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;
        shootMesh.SetActive(true);
        main_damage_trigger.doOnce = true;
        main_damage_trigger.canAttack = true;
        anim.SetTrigger("Shoot");
        player.rb.AddForce(-transform.forward * shootKickbackForce, ForceMode.Impulse);

        yield return new WaitForSeconds(attackDuration);
        ActivateCooldownMaterials();
        shootMesh.SetActive(false);
        main_damage_trigger.canAttack = false;

        yield return new WaitForSeconds(coolDownDuration);
        DeactivateCooldownMaterials();
        IsAttacking = false;
    }
}
