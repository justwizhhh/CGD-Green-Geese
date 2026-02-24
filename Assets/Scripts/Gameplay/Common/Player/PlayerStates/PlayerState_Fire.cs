using System.Collections;
using UnityEngine;

public class PlayerState_Fire : BasePlayerState
{
    // -----------------------------
    //
    // Player Status State - Deals gradual DPS damage to the player while attached
    //
    // -----------------------------

    public float DamageTickAmount;
    public float DamageTickDelay;

    private Attack damage_tick_attack;

    public override void Activate()
    {
        base.Activate();
        damage_tick_attack = new Attack
        {
            damage = DamageTickAmount,
            knockback = 0,
            owner = Owner.None
        };
        StartCoroutine(DamageTickTimer());

        GetComponentInChildren<ParticleSystem>().Play();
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
