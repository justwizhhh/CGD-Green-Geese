using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BaseShooterNode : BasePlayerAttackNode
{
    // -----------------------------
    //
    // Generic base class for all projectile-shooting weapon nodes in the game
    //
    // -----------------------------

    public FMODUnity.EventReference F_ChargeSoundEvent;
    public GameObject ProjectilePrefab;
    public Transform ProjectileSpawnPosition;
    public int ProjectilePoolSize;

    [Space(10)]
    [SerializeField] private float shootKickbackForce;

    protected bool is_in_cool_down;

    protected List<BaseProjectile> pooled_projectiles = new List<BaseProjectile>();

    private float current_throw_timer;

    private Rect ui_arrow_size;

    private Canvas ui;
    private RectTransform ui_sprite;
    private RectTransform ui_mask;
    private Animator ui_animator;

    public override void Awake()
    {
        base.Awake();

        for (int i = 0; i  < ProjectilePoolSize; i++)
        {
            GameObject new_projectile = Instantiate(ProjectilePrefab, transform);

            new_projectile.SetActive(false);
            pooled_projectiles.Add(new_projectile.GetComponent<BaseProjectile>());
        }
        ui = GetComponentInChildren<Canvas>();
        ui_mask = ui.GetComponentInChildren<Mask>().rectTransform;
        ui_sprite = ui_mask.GetChild(0).GetComponent<RectTransform>();
        ui_animator = ui.GetComponentInChildren<Animator>();

        ui_arrow_size = ui_sprite.rect;
        ui.enabled = false;
    }

    public override void OnAttack(bool input, bool updateChargeTime)
    {
        if (input == false)
            return;

        if (!is_in_cool_down && !IsAttacking)
        {
            charge_activated = !charge_activated;

            if (charge_activated)
            {
                ui_sprite.gameObject.SetActive(true);
                FMODUnity.RuntimeManager.PlayOneShot(F_ChargeSoundEvent);
            }

            if (current_throw_timer >= chargeDuration)
                base.OnAttack(input);
        }
    }

    IEnumerator AttackAction()
    {
        IsAttacking = true;
        player.rb.AddForce(-transform.forward * shootKickbackForce, ForceMode.Impulse);
        anim.SetTrigger("Shoot");
        yield return new WaitForSeconds(attackDuration);

        ShootProjectile();
        IsAttacking = false;
        is_in_cool_down = true;
        ActivateCooldownMaterials(); 
        yield return new WaitForSeconds(coolDownDuration);

        DeactivateCooldownMaterials();
        is_in_cool_down = false;
    }

    public virtual void ShootProjectile()
    {
        foreach (BaseProjectile projectile in pooled_projectiles)
        {
            if (!projectile.gameObject.activeSelf)
            {
                projectile.gameObject.transform.parent = null;
                projectile.gameObject.transform.position = ProjectileSpawnPosition.position;
                projectile.gameObject.transform.rotation = ProjectileSpawnPosition.rotation;
                projectile.damage_trigger._Owner = player._owner;
                projectile.gameObject.SetActive(true);

                break;
            }
        }
    }

    private void Update()
    {
        // If the player's attack input is held down, start a timer for throwing the ball
        // Do not detach the ball from the player until their throw is fully charged
        if (!charge_activated)
        {
            if (current_throw_timer > 0)
                current_throw_timer -= Time.deltaTime;

            if (current_throw_timer >= chargeDuration)
            {
                if (!IsAttacking && !is_in_cool_down)
                {
                    StartCoroutine(AttackAction());
                    current_throw_timer = 0;
                    charge_activated = false;
                    ui_sprite.gameObject.SetActive(false);
                }
            }

            anim.SetBool("Charging", false);
        }
        else
        {
            current_throw_timer += Time.deltaTime;
            anim.SetBool("Charging", true);
        }

        // Position the UI arrow in the shooting direction (AKA the player's forward direction)
        if (current_throw_timer > 0 && !is_in_cool_down && !IsAttacking)
        {
            ui_mask.sizeDelta = new Vector2(ui_arrow_size.width,
                Mathf.Lerp(
                0,
                ui_arrow_size.height,
                current_throw_timer / chargeDuration));

            // Enable/disable flashing animation if charge is full
            if (current_throw_timer >= chargeDuration)
            {
                ui_animator.SetBool("Charged", true);
            }
            else
            {
                ui_animator.SetBool("Charged", false);
            }
        }
        else
            ui_mask.sizeDelta = new Vector2(0, 0);

        ui.enabled = current_throw_timer > 0 ? true : false;
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        enabled = true;

        is_in_cool_down = false;

        current_throw_timer = 0;
        charge_activated = false;

        ui.enabled = true;
        ui_mask.sizeDelta = new Vector2(0, 0);
        ui_sprite.gameObject.SetActive(false);
        
        anim.SetBool("Charging", false);
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);

        is_in_cool_down = false;

        current_throw_timer = 0;
        charge_activated = false;

        ui.enabled = false;
        ui_mask.sizeDelta = new Vector2(0, 0);
        ui_sprite.gameObject.SetActive(false);

        enabled = false;
    }
}
