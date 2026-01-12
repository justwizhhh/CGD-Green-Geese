using System.Collections;
using UnityEngine;

public class Flamethrower : BasePlayerAttackNode
{
    public ParticleSystem particles;
    public BasePlayerState fireStatePrefab;
    public float fireStateDuration;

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
        particles.gameObject.SetActive(true);
        particles.Play();
        anim.SetBool("Attack", true);

        yield return new WaitForSeconds(attackDuration);
        mesh.material = cooldownMaterial;
        particles.gameObject.SetActive(false);
        anim.SetBool("Attack", false);

        yield return new WaitForSeconds(coolDownDuration);
        mesh.material = material_cache;
        IsAttacking = false;
    }
}
