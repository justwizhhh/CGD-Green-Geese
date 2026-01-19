using System.Collections;
using UnityEngine;

public class PopcornGun : BasePlayerAttackNode
{
    [Space(10)]
    [SerializeField] private float shootKickbackForce;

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
        main_damage_trigger.gameObject.SetActive(true);
        main_damage_trigger.canAttack = true;
        anim.SetTrigger("Shoot");
        player.rb.AddForce(-transform.forward * shootKickbackForce, ForceMode.Impulse);

        yield return new WaitForSeconds(attackDuration);
        mesh.material = cooldownMaterial;
        main_damage_trigger.canAttack = false;
        main_damage_trigger.gameObject.SetActive(false);

        yield return new WaitForSeconds(coolDownDuration);
        mesh.material = material_cache;
        IsAttacking = false;
    }
}
