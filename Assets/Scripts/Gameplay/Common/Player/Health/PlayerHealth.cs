using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Haptics;

public class PlayerHealth : MonoBehaviour, IAttackReciever
{
    [Header("Health Parameters")]
    public bool CanReceiveDamage;
    public bool CanReceiveKnockback;
    [SerializeField] private float max_health = 100;
    [SerializeField] private float deathDelayTime;

    [HideInInspector] public UnityEvent<Owner> m_PlayerAttacked = new UnityEvent<Owner>();

    [Space]
    [Header("Reaction Parameters")]
    public float KnockbackMultiplier;
    [SerializeField] private float knockback_per_velocity = 2;
    [SerializeField] private float invincibility_time = 0.2f;
    public Material InvincibilityMaterial;

    [Header("Rumble Parameters")]
    public float RumbleHitTime;
    public float RumbleHitIntensity;
    public float RumbleHeavyHitTime;
    public float RumbleDeathTime;
    public float RumbleDeathIntensity;

    [Header("Slow Motion Parameters")]
    [SerializeField] private CinemachineCamera _slowMotionHitCamera;
    [SerializeField] private CinemachineCamera _slowMotionDeathCamera;
    [SerializeField] private float slowMotionCooldown = 10;
    [SerializeField] private float slowMotionMinimumDamageStateChange = 5;
    [SerializeField] private float slowMotionHitAmount = 0.5f;
    [SerializeField] private float slowMotionDeathAmount = 0.5f;
    [SerializeField] private float slowMotionHitTime = 1f;
    [SerializeField] private float slowMotionDeathTime = 1f;
    [SerializeField] private float slowMotionKnockbackMass = 2f;
    [SerializeField] private float slowMotionKnockbackMultiplier = 1.5f;

    private Vector3 knockbackForceCache;

    [Space]
    [Header("Hit Flash Parameters")]
    public Material HitFlashMaterial;
    [SerializeField] private float HitFlashTime;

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

    private bool health_status_changed = false;

    [Space]
    [Header("Death Trigger (contains Vector3 to parse into something)")]
    [SerializeField] private UltEvents.UltEvent<Vector3> death_event;
    [SerializeField] private bool destroy_on_death = true;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference DeathSound;
    [SerializeField] private FMODUnity.EventReference SlowSound;

    private BasePlayerMovementNode current_movement_node;
    [HideInInspector] public PlayerController controller;
    private Rigidbody rb;

    float fixedDeltaTime;
    [HideInInspector] public float current_health;
    private bool is_player_flashing;
    private Dictionary<BasePlayerAttackNode, float> node_last_hit = new Dictionary<BasePlayerAttackNode, float>();
    private float last_slowMo = -100; // allow first slowmo frame 1

    void Start()
    {
        _slowMotionHitCamera.enabled = false;
        _slowMotionDeathCamera.enabled = false;
        current_health = max_health;
        controller = GetComponent<PlayerController>();
        rb = GetComponentInParent<Rigidbody>();

        if (controller != null)
            controller.AssignRingFlashSpeed(0);
    }

    // ------------------------------------
    // General use functions
    //
    // These will either be called by the player or other objects
    // ------------------------------------

    private bool InvincibilityFrames(Attack attack) 
    {
        if (attack.node == null)
            return false;
        if (!node_last_hit.ContainsKey(attack.node)) // If node never hit player
            return false;
        else if (node_last_hit[attack.node] + invincibility_time > Time.time) // Check node last hit time
            return true;

        return false;
    }

    public void TakeDamage(Attack attack)
    {
        if (InvincibilityFrames(attack) || (controller != null && controller.IsPlayerInvincible))
            return;

        if (attack.node != null)
        {
            if (node_last_hit.ContainsKey(attack.node))
            {
                node_last_hit[attack.node] = Time.time;
            }
            else
                node_last_hit.Add(attack.node, Time.time);
        }

        // Check for SFX
        FMOD.Studio.EventDescription event_description;
        FMODUnity.RuntimeManager.StudioSystem.getEvent(attack.soundPath.ToString(), out event_description);
        if (attack.soundPath != null && event_description.isValid())
        {
            FMODUnity.RuntimeManager.PlayOneShot(attack.soundPath, attack.position);
        }

        if (CanReceiveDamage)
        {
            //Debug.Log($"Attack: {attack.node} Dealt: {attack.damage} (Knockback: {attack.knockback})");
            current_health -= attack.damage;

            UpdateHealthVisuals(attack);

            if (controller != null)
                controller.anim.SetTrigger("Damage");
        }

        m_PlayerAttacked.Invoke(attack.owner);
        damage_event.Invoke(attack.position, attack.direction);

        // Trigger controller rumble if the input device allows for it
        if (controller != null)
        {
            bool is_kill = current_health <= 0;

            float time = is_kill ? RumbleDeathTime : health_status_changed ? RumbleHeavyHitTime : RumbleHitTime;
            StartCoroutine(Rumble(controller, attack, time));
        }
    }

    private IEnumerator Rumble(PlayerController controller, Attack attack, float rumble_time)
    {
        if (controller != null)
        {
            controller.thisController = Gamepad.all[Mathf.Clamp((int)attack.owner - 1, 0, 3)];

            if (controller.thisController != null)
            {
                if (controller.thisController is IDualMotorRumble)
                {
                    float rumble_intensity = rumble_time == RumbleDeathTime ? RumbleDeathIntensity : RumbleHitIntensity;

                    controller.thisController.SetMotorSpeeds(rumble_intensity, rumble_intensity * 2);
                    yield return new WaitForSecondsRealtime(rumble_time);
                    controller.thisController.SetMotorSpeeds(0f, 0f);
                    health_status_changed = false;
                }
                else
                {
                    Debug.Log("No rumble detected for " + controller.thisController.displayName);
                }
            }
            else
            {
                Debug.Log("No controller detected for rumble");
            }
        }
    }

    public void TakeKnockback(Attack attack, bool is_damage_dependent = true)
    {
        if (!attack.soundPath.IsNull)
        {
            FMODUnity.RuntimeManager.PlayOneShot(attack.soundPath, attack.position);
        }

        if (CanReceiveKnockback)
        {
            if (attack.reaction == ReactionType.Knockback)
            {
                // Knockback can be set to either scale based on dealt damage,
                // or be managed by a separate 'knockback' value inside the 'Attack' struct
                Vector3 force = Vector3.zero;

                if (is_damage_dependent)
                {
                    force = attack.direction * (attack.damage * knockback_per_velocity) * KnockbackMultiplier;
                }
                else
                {
                    force = attack.direction * attack.knockback * KnockbackMultiplier;
                }

                // Don't force the opponent player downwards if you're already on the ground 
                if (controller != null && controller._nodeManager._movement_node.IsGrounded)
                {
                    force.y = Mathf.Max(0, force.y);
                }

                rb.AddForce(force, ForceMode.Impulse);
                knockbackForceCache = new Vector3(
                    force.x * slowMotionKnockbackMultiplier,
                    force.y,
                    force.z * slowMotionKnockbackMultiplier);

                Debug.Log(knockbackForceCache);
            }
        }
    }

    public void ChangeMovementNodeValues(BasePlayerMovementNode attached_movement)
    {
        if (attached_movement != null)
        {
            current_movement_node = attached_movement;

            if (attached_movement.MaxHealthOverride > 0)
                current_health = attached_movement.MaxHealthOverride;
            else
                current_health = max_health;

            if (attached_movement.KnockbackMultiplier > 0)
                KnockbackMultiplier = attached_movement.KnockbackMultiplier;
            else
                KnockbackMultiplier = 1;
        }
        else
        {
            current_health = max_health;
            KnockbackMultiplier = 1;
        }
    }

    [ContextMenu("Reset Health")]
    public void ResetHealth()
    {
        if (current_movement_node != null)
        {
            current_health = current_movement_node.MaxHealthOverride;
            KnockbackMultiplier = current_movement_node.KnockbackMultiplier;
        }
        else
        {
            current_health = max_health;
            KnockbackMultiplier = 1;
        }

        controller.IsPlayerInvincible = false;

        reset_VFX_event.InvokeSafe();

        // Stop the player from being invisible and turn all player-related meshes back on again
        var meshes = GetComponentsInChildren<MeshRenderer>(true);
        foreach (var mesh in meshes)
        {
            if (mesh.GetComponent<BaseMovementAction>() == null)
                mesh.enabled = true;
        }

        foreach (var sprite in GetComponentsInChildren<SpriteRenderer>(true))
        {
            sprite.enabled = true;
        }

        // Re-enable all VFX-related trigger logic
        major_damage_event_triggered = false;
        minor_damage_event_triggered = false;
        signs_of_damage_event_triggered = false;

        health_status_changed = false;

        controller.AssignRingFlashSpeed(0);

        if (is_player_flashing)
        {
            ForceRemoveHitFlash();
        }
    }

    // ------------------------------------
    // Private player-specific logic
    // ------------------------------------

    private void UpdateHealthVisuals(Attack attack)
    {
        if (current_health < 0)
        {
            //die
            death_event.InvokeSafe(transform.position);
            //controller.rb.
            DramaticSlowMotion(attack, true);
            Invoke("Die", deathDelayTime);
        }
        else
        {
            // Apply hit flash effect to the player
            if (is_player_flashing)
            {
                ForceRemoveHitFlash();
            }
            StartCoroutine(HitFlashTimer());

            // Apply VFX particles to indicate different health amounts
            if (current_health <= major_damage_threshold)
            {
                if (!major_damage_event_triggered)
                {
                    if (IsStateChangeIsDramaticEnough(attack)) 
                    {
                        DramaticSlowMotion(attack, false);
                    }
                    major_damage_event.Invoke();
                    major_damage_event_triggered = true;
                    health_status_changed = true;
                    controller.anim.SetTrigger("Hitstun");
                }
            }
            else if (current_health <= minor_damage_threshold)
            {
                if (!minor_damage_event_triggered)
                {
                    if (IsStateChangeIsDramaticEnough(attack))
                    {
                        DramaticSlowMotion(attack, false);
                    }
                    minor_damage_event.Invoke();
                    minor_damage_event_triggered = true;
                    health_status_changed = true;
                    controller.anim.SetTrigger("Hitstun");
                }
            }
            else if (current_health <= signs_of_damage_threshold)
            {
                if (!signs_of_damage_event_triggered)
                {
                    if (IsStateChangeIsDramaticEnough(attack))
                    {
                        DramaticSlowMotion(attack, false);
                    }
                    signs_of_damage_event.Invoke();
                    signs_of_damage_event_triggered = true;
                    health_status_changed = true;
                    controller.anim.SetTrigger("Hitstun");
                }
            }
            else
            {
                controller.anim.SetTrigger("Damage");
            }
        }
    }

    private bool IsStateChangeIsDramaticEnough(Attack attack) 
    {
        return attack.damage > slowMotionMinimumDamageStateChange;
    }

    public void DramaticSlowMotion(Attack attack, bool is_death) 
    {
        DramaticSlowMotion(attack.position, is_death);
    }

    public void DramaticSlowMotion(Vector3 dramaticPoint, bool is_death, float slowMoTimeModifier = 1) 
    {
        if (Time.time < last_slowMo + slowMotionCooldown) 
        {
            Debug.Log("Slow Motion On Cooldown");
            return;
        }

        last_slowMo = Time.time;
        Debug.Log("Starting Slow Motion");
        if (!SlowSound.IsNull)
        {
            FMODUnity.RuntimeManager.PlayOneShot(SlowSound);
        }

        StartCoroutine(SlowMotionRoutine(is_death));
    }

    private IEnumerator SlowMotionRoutine(bool is_death) 
    {
        if (is_death)
        {
            _slowMotionDeathCamera.enabled = true;
            Time.timeScale = slowMotionDeathAmount;
            fixedDeltaTime = Time.fixedDeltaTime;
            Time.fixedDeltaTime = Time.fixedDeltaTime * slowMotionDeathAmount;
            controller.rb.mass = slowMotionKnockbackMass;
            yield return new WaitForSecondsRealtime(slowMotionDeathTime);
            _slowMotionDeathCamera.enabled = false;
            Time.fixedDeltaTime = fixedDeltaTime;
            Time.timeScale = 1;
            controller.rb.mass = 2;
        }
        else
        {
            _slowMotionHitCamera.enabled = true;
            Time.timeScale = slowMotionHitAmount;
            fixedDeltaTime = Time.fixedDeltaTime;
            Time.fixedDeltaTime = Time.fixedDeltaTime * slowMotionHitAmount;
            controller.rb.mass = slowMotionKnockbackMass;
            yield return new WaitForSecondsRealtime(slowMotionHitTime);
            _slowMotionHitCamera.enabled = false;
            Time.fixedDeltaTime = fixedDeltaTime;
            Time.timeScale = 1;
            controller.rb.mass = 2;

            if (knockbackForceCache != Vector3.zero)
            {
                controller.rb.AddForce(knockbackForceCache, ForceMode.Impulse);
                knockbackForceCache = Vector3.zero;
            }
        }
    }

    private IEnumerator HitFlashTimer()
    {
        // Apply a white flashing material to it for a short burst of time
        is_player_flashing = true;
        List<MeshRenderer> meshes_cache = GetComponentsInChildren<MeshRenderer>(true).ToList();
        meshes_cache.Remove(controller.HighlightRingMesh);

        foreach (var mesh in meshes_cache)
        {
            List<Material> new_materials = mesh.materials.ToList();
            new_materials.Add(HitFlashMaterial);
            mesh.materials = new_materials.ToArray();
        }

        yield return new WaitForSeconds(HitFlashTime);

        // Make the player semi-transparent while they're invincibile
        foreach (var mesh in meshes_cache)
        {
            List<Material> new_materials = mesh.materials.ToList();
            new_materials.Remove(new_materials.Find(x => x.name.Contains(HitFlashMaterial.name)));
            new_materials.Add(InvincibilityMaterial);
            mesh.materials = new_materials.ToArray();
        }

        yield return new WaitForSeconds(invincibility_time);

        foreach (var mesh in meshes_cache)
        {
            if (mesh != null)
            {
                List<Material> new_materials = mesh.materials.ToList();
                new_materials.Remove(new_materials.Find(x => x.name.Contains(InvincibilityMaterial.name)));
                mesh.materials = new_materials.ToArray();
            }
        }

        is_player_flashing = false;
    }

    public void ForceRemoveHitFlash()
    {
        StopCoroutine(HitFlashTimer());
        
        List<MeshRenderer> meshes = GetComponentsInChildren<MeshRenderer>(true).ToList();
        meshes.Remove(controller.HighlightRingMesh);

        foreach (var mesh in meshes)
        {
            List<Material> new_materials = mesh.materials.ToList();
            var flash_material = new_materials.Find(x => x.name.Contains(HitFlashMaterial.name));
            var invinc_material = new_materials.Find(x => x.name.Contains(InvincibilityMaterial.name));

            if (flash_material != null)
                new_materials.Remove(flash_material);
            if (invinc_material != null)
                new_materials.Remove(invinc_material);

            mesh.materials = new_materials.ToArray();
        }
    }

    private void Die()
    {
        if (destroy_on_death)
        {
            if (fixedDeltaTime != 0) //Handle slow-mo deaths
            {
                Time.fixedDeltaTime = fixedDeltaTime;
                Time.timeScale = 1;
            }
            Destroy(gameObject);
            return;
        }
        this.enabled = false;

        controller.DisableCollision();
        var meshes = GetComponentsInChildren<MeshRenderer>();
        foreach (var mesh in meshes)
        {
            mesh.enabled = false;
        }

        foreach (var sprite in GetComponentsInChildren<SpriteRenderer>(true))
        {
            sprite.enabled = false;
        }

        if (!DeathSound.IsNull)
        {
            FMODUnity.RuntimeManager.PlayOneShot(DeathSound);
        }
    }
}
