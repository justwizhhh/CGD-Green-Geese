using System.Collections;
using UnityEngine;

public class PlayerState_Fire : BasePlayerState
{
    // -----------------------------
    //
    // Player Status State - Deals gradual DPS damage to the player while attached
    //
    // -----------------------------

    public float CollisionDamage;

    [Space(10)]
    public float DamageTickAmount;
    public float DamageTickDelay;

    private Attack damage_tick_attack;
    private Attack damage_tick_collision;

    public override void Activate(float duration_time)
    {
        base.Activate(duration_time);
        damage_tick_attack = new Attack
        {
            damage = DamageTickAmount,
            knockback = 0,
            owner = Owner.None
        };
        damage_tick_collision = new Attack
        {
            damage = CollisionDamage,
            knockback = 0,
            owner = Owner.None
        };

        player.health.TakeDamage(damage_tick_collision);
        player.health.TakeKnockback(damage_tick_attack);
        StartCoroutine(DamageTickTimer());

        GetComponentInChildren<ParticleSystem>().Play();
    }

    public override void StackExistingEffect(float additional_time)
    {
        base.StackExistingEffect(additional_time);
        player.health.TakeDamage(damage_tick_collision);
        Debug.Log(timer);
    }

    private IEnumerator DamageTickTimer()
    {
        while (enabled)
        {
            yield return new WaitForSeconds(DamageTickDelay);
            player.health.TakeDamage(damage_tick_attack);
        }
    }

    public override void Deactivate()
    {
        base.Deactivate();
        StopAllCoroutines();
    }
}
