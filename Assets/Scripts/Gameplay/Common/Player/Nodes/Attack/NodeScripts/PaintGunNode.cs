using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PaintGunNode : BasePlayerAttackNode
{
    /*Idea for paint cannon, does 25 initial damage, and then applies painted affect, which deals  25 damage which heals over time
     means player has to run away to get the health back otherwise they die*/

    public GameObject PaintProjectile;
    public Transform ProjectileSpawnPosition;
    public int ProjectilePoolSize;

    private bool is_in_cool_down;

    private List<GameObject> pooled_projectiles = new List<GameObject>();

    [SerializeField] private float current_throw_timer;

    private Rect ui_arrow_size;

    private Canvas ui;
    private RectTransform ui_sprite;
    private RectTransform ui_mask;


    public override void Awake()
    {
        base.Awake();

        for (int i = 0; i  < ProjectilePoolSize; i++)
        {
            GameObject new_projectile = Instantiate(PaintProjectile, transform);

            new_projectile.SetActive(false);
            pooled_projectiles.Add(new_projectile);
        }
        ui = GetComponentInChildren<Canvas>();
        ui_mask = ui.GetComponentInChildren<Mask>().rectTransform;
        ui_sprite = ui_mask.GetChild(0).GetComponent<RectTransform>();

        ui_arrow_size = ui_sprite.rect;
    }

    public override void OnAttack(bool input)
    {
        if (input == false)
            return;

        if (!is_in_cool_down && !IsAttacking)
        {
            charge_activated = !charge_activated;

            if (current_throw_timer >= chargeDuration)
                base.OnAttack(input);
        }
    }

    IEnumerator AttackAction()
    {
        IsAttacking = true;
        ShootProjectile();
        anim.SetTrigger("Swing");
        yield return new WaitForSeconds(attackDuration);

        IsAttacking = false;
        is_in_cool_down = true;
        ActivateCooldownMaterials(); 
        yield return new WaitForSeconds(coolDownDuration);

        DeactivateCooldownMaterials();
        is_in_cool_down = false;
    }

    private void ShootProjectile()
    {
        foreach (GameObject projectile in pooled_projectiles)
            if (!projectile.activeSelf)
            {
                projectile.transform.parent = null;
                projectile.transform.position = ProjectileSpawnPosition.position;
                projectile.transform.rotation = ProjectileSpawnPosition.rotation;
                projectile.SetActive(true);

                break;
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
        }
        else
            ui_mask.sizeDelta = new Vector2(0, 0);
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        enabled = true;

        current_throw_timer = 0;
        charge_activated = false;
        anim.SetBool("Charging", false);
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        base.OnNodeDetatch(pointDetachedFrom);
        current_throw_timer = 0;
        charge_activated = false;

        enabled = false;
    }
}
