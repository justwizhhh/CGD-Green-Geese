using System.Collections;
using UnityEngine;

public class Flamethrower : BasePlayerAttackNode
{
    [Space(10)]
    public ParticleSystem particles;
    public FlamethrowerTrigger triggerObject;
    public BasePlayerState fireStatePrefab;
    public float fireStateDuration;

    [Space(10)]
    public float attackDelayTime;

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

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        triggerObject.GetOwnerPlayer();
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);

        mesh.material = material_cache;
        DisableAttack();
        IsAttacking = false;
    }

    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
            StartCoroutine("AttackWait");
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;
        main_damage_trigger.canAttack = true;
        triggerObject.enabled = true;
        particles.Play();
        anim.SetBool("Attack", true);

        yield return new WaitForSeconds(attackDuration);
        mesh.material = cooldownMaterial;
        DisableAttack();

        yield return new WaitForSeconds(coolDownDuration);
        mesh.material = material_cache;
        IsAttacking = false;
    }

    private void DisableAttack()
    {
        Debug.Log("Attack over");
        main_damage_trigger.canAttack = false;
        triggerObject.enabled = false;
        anim.SetBool("Attack", false);
    }
}
