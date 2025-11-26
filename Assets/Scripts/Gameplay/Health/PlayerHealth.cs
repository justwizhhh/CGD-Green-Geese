using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IAttackReciever
{
    [Header("Health Parameters")]
    [Range(0, 200)]
    public bool CanReceiveDamage;
    public bool CanReceiveKnockback;
    [SerializeField] private float max_health = 100;

    [Space]

    [Header("Reaction Parameters")]
    [SerializeField] private float knockback_per_velocity = 2;
    [SerializeField] private float invincibility_time = 0.2f;

    [Space]

    [Header("VFX Damage (Contains Hit Position / Hit Direction)")]
    [SerializeField] private UltEvents.UltEvent<Vector3, Vector3> damage_event;

    [Space]

    [Header("VFX Events Current Health")]
    [Space]
    [SerializeField] private UltEvents.UltEvent reset_VFX_event;

    [Space]
    [SerializeField] private float signs_of_damage_threshold;
    [SerializeField] private UltEvents.UltEvent signs_of_damage_event;
    private bool signs_of_damage_event_triggered = false;

    [Space]
    [SerializeField] private float minor_damage_threshold;
    [SerializeField] private UltEvents.UltEvent minor_damage_event;
    private bool minor_damage_event_triggered = false;

    [Space]
    [SerializeField] private float major_damage_threshold;
    [SerializeField] private UltEvents.UltEvent major_damage_event;
    private bool major_damage_event_triggered = false;

    [Space]

    [Header("Death Trigger (contains Vector3 to parse into something)")]
    [SerializeField] private UltEvents.UltEvent<Vector3> death_event;
    [SerializeField] private bool destroy_on_death = true;

    [Space]

    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference DeathSound;

    private Rigidbody rb;
    private float current_health;
    private float last_hit = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        current_health = max_health;
        rb = GetComponentInParent<Rigidbody>();
    }

    public void TakeDamage(Attack attack)
    {
        if (last_hit + invincibility_time > Time.time) 
            return;

        last_hit = Time.time;

        //Check for SFX
        FMOD.Studio.EventDescription event_description;
        FMODUnity.RuntimeManager.StudioSystem.getEvent(attack.soundPath.ToString(), out event_description);
        if (attack.soundPath != null && event_description.isValid())
        {
            FMODUnity.RuntimeManager.PlayOneShot(attack.soundPath, attack.position);
        }

        if (CanReceiveDamage)
        {
            Debug.Log(attack.damage);
            current_health -= attack.damage;

            HealthThresholds();
        }

        if (CanReceiveKnockback)
        {
            if (attack.reaction == ReactionType.Knockback)
            {
                KnockbackPlayer(attack);
            }
        }

        damage_event.InvokeSafe(attack.position, attack.direction);
    }

    private void KnockbackPlayer(Attack attack)
    {
        Vector3 force = attack.direction * attack.damage * knockback_per_velocity;
        rb.AddForce(force, ForceMode.Impulse);
    }

    private void HealthThresholds()
    {
        if (current_health < 0)
        {
            //die
            Die();
        }
        else if (current_health <= major_damage_threshold)
        {
            if (!major_damage_event_triggered)
            {
                major_damage_event?.Invoke();
                major_damage_event_triggered = true;
            }
        }
        else if (current_health <= minor_damage_threshold)
        {
            if (!minor_damage_event_triggered)
            {
                minor_damage_event?.Invoke();
                minor_damage_event_triggered = true;
            }
        }
        else if (current_health <= signs_of_damage_threshold)
        {
            if (!signs_of_damage_event_triggered)
            {
                signs_of_damage_event?.Invoke();
                signs_of_damage_event_triggered = true;
            }
        }
    }

    private void Die()
    {
        death_event.InvokeSafe(transform.position);
        FMODUnity.RuntimeManager.PlayOneShot(DeathSound);

        if (destroy_on_death)
            Destroy(gameObject);
        this.enabled = false;

        var meshes = GetComponentsInChildren<MeshRenderer>();
        foreach (var mesh in meshes)
        {
            mesh.enabled = false;
        }
    }

    public void ResetHealth()
    {
        current_health = max_health;
        reset_VFX_event.InvokeSafe();

        var meshes = GetComponentsInChildren<MeshRenderer>(true);
        foreach (var mesh in meshes)
        {
            mesh.enabled = true;
        }
    }
}
