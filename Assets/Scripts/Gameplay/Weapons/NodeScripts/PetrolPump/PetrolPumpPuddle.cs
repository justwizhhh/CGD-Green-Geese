using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PetrolPumpPuddle : MonoBehaviour
{
    public float ShrinkDelay;
    public float ShrinkSpeed;

    [Space(10)]
    public float DamageTick;
    public float DamageTime;

    private bool can_shrink = false;
    private Vector3 scale_cache;
    private float damage_timer;

    private List<PlayerHealth> players = new List<PlayerHealth>();

    private void OnEnable()
    {
        scale_cache = transform.localScale;
        StartCoroutine(ShrinkTimer());
    }

    private IEnumerator ShrinkTimer()
    {
        yield return new WaitForSeconds(ShrinkDelay);
        can_shrink = true;
        StopCoroutine(ShrinkTimer());
    }

    // ------------------------------------
    //
    // This keeps track of which players the puddle should apply damage to
    //
    // ------------------------------------
    private void OnCollisionEnter(Collision collision)
    {
        PlayerHealth player;
        collision.gameObject.TryGetComponent<PlayerHealth>(out player);
        if (player != null)
        {
            players.Add(player);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        PlayerHealth player;
        collision.gameObject.TryGetComponent<PlayerHealth>(out player);
        if (player != null)
        {
            if (players.Contains(player))
            {
                players.Remove(player);
            }
        }
    }

    private void Update()
    {
        // Deal small gradual ticks of damage on the player(s)
        if (players.Count != 0)
        {
            damage_timer += Time.deltaTime;
            if (damage_timer >= DamageTime)
            {
                damage_timer -= damage_timer;

                Attack tick_attack = new Attack
                {
                    damage = DamageTick,
                    owner = Owner.None,
                    position = transform.position,
                    direction = Vector3.zero
                };

                foreach (var player in players)
                {
                    player.TakeDamage(tick_attack);
                }
            }
        }

        // Make the puddle disappear by shrinking over time
        if (can_shrink)
        {
            transform.localScale -= new Vector3(ShrinkSpeed * Time.deltaTime, 0, ShrinkSpeed * Time.deltaTime);
            if (transform.localScale.x <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
