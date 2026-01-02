using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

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

    [Space(10)]
    public Material CooldownMaterial;

    private Material material_cache;
    private MeshRenderer mesh;

    private void Awake()
    {
        mesh = GetComponentInChildren<MeshRenderer>();
        material_cache = mesh.material;

        anim = GetComponent<Animator>();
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
        mesh.material = CooldownMaterial;
        yield return new WaitForSeconds(coolDownDuration);

        IsAttacking = false;
        mesh.material = material_cache;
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
        mesh.material = CooldownMaterial;
        anim.SetBool("Pop", false);
        yield return new WaitForSeconds(poppedDuration);

        IsPopped = false;
        mesh.material = material_cache;
    }
}
