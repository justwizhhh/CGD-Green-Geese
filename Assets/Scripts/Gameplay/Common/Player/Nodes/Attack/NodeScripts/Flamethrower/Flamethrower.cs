using System.Collections;
using UnityEngine;

public class Flamethrower : BasePlayerAttackNode
{
    [Space(10)]
    public ParticleSystem particles;
    public FlamethrowerTrigger triggerObject;
    public BasePlayerState fireStatePrefab;

    [Space(10)]
    public float fireStateDuration;
    public float fireStateStackTime;

    [Space(10)]
    public float attackDelayTime;

    public FMODUnity.EventReference FlameSoundEvent;
    FMOD.Studio.EventInstance FlameSound;

    public override void Awake()
    {
        base.Awake();
        FlameSound = FMODUnity.RuntimeManager.CreateInstance(FlameSoundEvent);
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        triggerObject.GetOwnerPlayer();
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);

        DisableAttack();
        IsAttacking = false;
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
        yield return new WaitForSeconds(attackDelayTime);

        FlameSound.start();
        FlameSound.setParameterByName("loop", 1.0f);

        IsAttacking = true;
        triggerObject.enabled = true;
        particles.Play();
        anim.SetBool("Attack", true);

        yield return new WaitForSeconds(attackDuration);
        ActivateCooldownMaterials();
        DisableAttack();

        yield return new WaitForSeconds(coolDownDuration);
        DeactivateCooldownMaterials();
        IsAttacking = false;
    }

    private void DisableAttack()
    {
        // audio:
        // set loop to false
        FlameSound.setParameterByName("loop", 0.0f);

        Debug.Log("Attack over");
        particles.Stop();
        triggerObject.enabled = false;
        anim.SetBool("Attack", false);
    }
}
