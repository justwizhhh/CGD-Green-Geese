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

    [Space]
    public float AnimSpinSpeed;

    private bool resistance_active;
    private float resistance_cache;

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

            resistance_active = true;
            is_on_cooldown = true;
            StartCoroutine(ShieldTimer());
        }
    }

    private void Update()
    {
        if (resistance_active)
        {
            shield_mesh.transform.Rotate(new Vector3(0, AnimSpinSpeed * Time.deltaTime, 0));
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

        resistance_active = false;
    }

    private void OnDisable()
    {
        if (player != null)
        {
            StopAllCoroutines();
            is_on_cooldown = false;
            DisableShield();

            is_on_cooldown = false;
        }
    }
}
