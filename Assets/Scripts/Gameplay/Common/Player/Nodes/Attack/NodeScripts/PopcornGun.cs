using System.Collections;
using UnityEngine;

public class PopcornGun : BasePlayerAttackNode
{
    [SerializeField] private DamageTrigger damageTrigger;
    [SerializeField] private float shootKickbackForce;

    [Space(10)]
    [SerializeField] private float attackDuration;
    [SerializeField] private float coolDownDuration;

    [Space(10)]
    [SerializeField] Material cooldownMaterial;

    private Material material_cache;
    private MeshRenderer mesh;

    public override void Awake()
    {
        base.Awake();

        mesh = GetComponentInChildren<MeshRenderer>();
        material_cache = mesh.material;
    }

    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
            StartCoroutine("AttackWait");
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;
        damageTrigger.canAttack = true;
        damageTrigger.gameObject.SetActive(true);
        anim.SetTrigger("Shoot");
        player.rb.AddForce(-transform.forward * shootKickbackForce, ForceMode.Impulse);

        yield return new WaitForSeconds(attackDuration);
        mesh.material = cooldownMaterial;
        damageTrigger.canAttack = false;
        damageTrigger.gameObject.SetActive(false);

        yield return new WaitForSeconds(coolDownDuration);
        mesh.material = material_cache;
        IsAttacking = false;
    }
}
