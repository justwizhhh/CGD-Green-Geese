using UnityEngine;
using System.Collections;

public class ShieldNode : BasePlayerAttackNode
{
    [Space(10)]
    [SerializeField] private DamageTrigger knockbackArea;
    [SerializeField] private float burstDuration;
    [SerializeField] private float poppedDuration;

    public bool IsPopped = false;

    public FMODUnity.EventReference PoppedEvent;

    private float cooldownDurationCache;

    public override void Awake()
    {
        base.Awake();
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);
        player.IsPlayerInvincible = false;
    }

    // Begin inflation of airbag
    public override void OnAttack(bool input, bool updateChargeTime)
    {
        if (input && !IsAttacking && !IsPopped)
        {
            base.OnAttack(input);
            if (cooldownDurationCache != 0)
            {
                coolDownDuration = cooldownDurationCache;
            }

            StartCoroutine("AttackWait");
        }
    }

    // Airbag inflation animation
    IEnumerator AttackWait()
    {
        IsAttacking = true;
        player.IsPlayerInvincible = true;

        // Inflate Sound
        anim.SetBool("Attack", true);
        yield return new WaitForSeconds(attackDuration);

        // Deflate Sound
        anim.SetBool("Attack", false);
        yield return new WaitForSeconds(coolDownDuration);

        IsAttacking = false;
        player.IsPlayerInvincible = false;

        if (!IsPopped)
        {
            DeactivateCooldownMaterials();
        }
    }

    public void Burst()
    {
        knockbackArea.gameObject.SetActive(true);
        knockbackArea._Owner = player._owner;
        knockbackArea.canAttack = true;
        StartCoroutine(BurstWait());
        FMOD.Studio.EventInstance pop = FMODUnity.RuntimeManager.CreateInstance(PoppedEvent);
        pop.start();


        StopCoroutine(AttackWait());
        IsAttacking = false;
    }

    // Burst animation and enabling of windbox (what actually applies stunning and knockback on the opponent player)
    IEnumerator BurstWait()
    {
        anim.SetBool("Pop", true);
        yield return new WaitForSeconds(burstDuration);

        knockbackArea.canAttack = false;
        knockbackArea.gameObject.SetActive(false);
        player.IsPlayerInvincible = false;
        cooldownDurationCache = coolDownDuration;
        coolDownDuration = poppedDuration;
        cooldownStartTime = Time.timeSinceLevelLoad;
        ActivateCooldownMaterials();
        anim.SetBool("Pop", false);
        yield return new WaitForSeconds(poppedDuration);

        IsPopped = false;
        DeactivateCooldownMaterials();
    }
}
