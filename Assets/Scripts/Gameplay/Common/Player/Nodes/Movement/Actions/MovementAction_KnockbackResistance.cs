using System.Collections;
using UnityEngine;

public class MovementAction_KnockbackResistance : BaseMovementAction
{
    // ------------------------------------
    //
    // Player Movement Action - temporarily changes how much knockback the player can absorb for a short period of time
    //
    // ------------------------------------

    public float ShieldResistance;
    public float DurationTime;
    public float CooldownTime;

    private float resistance_cache;
    private bool is_on_cooldown;

    private GameObject shield_mesh;

    public void ActivateShield()
    {
        if (!is_on_cooldown)
        {
            GetPlayerRefs();
            shield_mesh = transform.GetChild(0).gameObject;

            resistance_cache = player.health.KnockbackResistance;
            player.health.KnockbackResistance = ShieldResistance;
            shield_mesh.SetActive(true);

            is_on_cooldown = true;
            StartCoroutine(ShieldTimer());
        }
    }

    private IEnumerator ShieldTimer()
    {
        yield return new WaitForSeconds(DurationTime);
        DisableShield();
        StartCoroutine(CooldownTimer());
    }

    private void DisableShield()
    {
        player.health.KnockbackResistance = resistance_cache;
        shield_mesh.SetActive(false);
    }

    private IEnumerator CooldownTimer()
    {
        yield return new WaitForSeconds(CooldownTime);
        is_on_cooldown = false;
    }

    private void OnDisable()
    {
        if (player != null)
        {
            StopAllCoroutines();
            is_on_cooldown = false;
            DisableShield();
        }
    }
}
