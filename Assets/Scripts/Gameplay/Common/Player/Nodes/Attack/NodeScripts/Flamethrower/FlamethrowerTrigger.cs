using UnityEngine;

public class FlamethrowerTrigger : MonoBehaviour
{
    private Flamethrower flamethrower;
    private DamageTrigger damageTrigger;
    private PlayerController owner_player;

    private float damage_tick_timer;

    private void OnEnable()
    {
        flamethrower = GetComponentInParent<Flamethrower>();
        damageTrigger = GetComponent<DamageTrigger>();
    }

    public void GetOwnerPlayer()
    {
        owner_player = GetComponentInParent<PlayerController>();
    }

    private PlayerController GetPlayer(GameObject other)
    {
        PlayerController player = null;
        other.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            if (player != owner_player)
            {
                return player;
            }
        }
        return null;
    }

    private void OnParticleCollision(GameObject other)
    {
        if (other != null)
        {
            if (GetPlayer(other) != null)
            {
                GetPlayer(other).AssignPlayerState(flamethrower.fireStatePrefab, flamethrower.fireStateDuration);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (GetPlayer(other.gameObject) != null)
        {
            damage_tick_timer += Time.deltaTime;
            if (damage_tick_timer >= flamethrower.attackDelayTime)
            {
                damageTrigger.doOnce = true;
                damageTrigger.canAttack = true;
                damage_tick_timer = 0;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (GetPlayer(other.gameObject) != null)
        {
            damage_tick_timer = 0;
        }
    }
}
