using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AxeNode : BasePlayerAttackNode
{
    [SerializeField] private FMODUnity.EventReference ChargeEvent;
    
    private float current_charge_timer;

    private Canvas ui;
    private RectTransform ui_sprite;
    private Slider ui_slider;
    private Animator ui_animator;
    private bool input_attack_previous;
    public override void Awake()
    {
        base.Awake();
        
        ui = GetComponentInChildren<Canvas>();
        if (ui != null)
        {
            ui_slider = ui.GetComponentInChildren<Slider>();
            ui_sprite = ui_slider.transform.GetChild(0).GetComponent<RectTransform>();
            ui_animator = ui.GetComponentInChildren<Animator>();

            ui_sprite.gameObject.SetActive(false);
            ui.enabled = false;
        }
    }

    private void ColliderToggle(bool active)
    {
        foreach (Collider collider in colliders)
        {
            if (collider.isTrigger == false)
            {
                collider.enabled = active;
            }
        }
    }

    private void ResetAxeAttack()
    {
        charge_activated = false;
        current_charge_timer = 0;
        ui_slider.value = 0;

        anim.SetTrigger("Reset");
        anim.enabled = false;
        IsAttacking = false;
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        ResetAxeAttack();
        
        enabled = true;

        anim.enabled = true;
        anim.SetBool("IsSwinging", false);
        if (pointAttachedTo == AttachNodeManager.AttachPoint.Weapon2)
        {
            anim.SetBool("Invert", true);
            Debug.Log("Inverted"); 
            ui.transform.localScale = new Vector3(Mathf.Abs(ui.transform.localScale.x) * -1, ui.transform.localScale.y, ui.transform.localScale.z);
            ui.transform.localRotation = new Quaternion(90, 0, 0, 90);
        }
        else
        {
            anim.SetBool("Invert", false);
            ui.transform.localScale = new Vector3(Mathf.Abs(ui.transform.localScale.x), ui.transform.localScale.y, ui.transform.localScale.z);
        }

        anim.SetTrigger("Reset");
        swing_activated = false;
        ui_sprite.gameObject.SetActive(false);

        ColliderToggle(false);
    }

    public override void OnAttack(bool input, bool updateChargeTime)
    {
        if (input_attack_previous == input)
            return;
        if (input == true && !IsAttacking)
        {
            if (charge_activated && current_charge_timer >= chargeDuration)
            {
                charge_activated = false;
                ui_sprite.gameObject.SetActive(false);
            }
            else
            {
                charge_activated = true;
                if (current_charge_timer == 0)
                {
                    chargeStartTime = Time.timeSinceLevelLoad;
                    FMODUnity.RuntimeManager.PlayOneShot(ChargeEvent);
                }
                    
                ui_sprite.gameObject.SetActive(true);
            }
        }

        base.OnAttack(input, false);
    }

    private void Update()
    {
        if (!charge_activated)
        {
            if (current_charge_timer >= chargeDuration)
            {
                StartCoroutine("AttackAction");
                charge_activated = false;
                current_charge_timer = 0;
                ui_sprite.gameObject.SetActive(false);
            }
            else
            {
                current_charge_timer = 0;
            }

            anim.SetBool("IsSwinging", false);
            swing_activated = false;
        }
        else
        {
            current_charge_timer += Time.deltaTime;

            if (!swing_activated)
            {
                anim.SetBool("IsSwinging", true);
                swing_activated = true;
            }
        }

        // Position the UI arrow in the axe's charging direction
        if (current_charge_timer > 0)
        {
            ui_slider.value = Mathf.Lerp(0, 1, current_charge_timer / chargeDuration);

            // Enable/disable flashing animation if charge is full
            if (current_charge_timer >= chargeDuration)
            {
                ui_animator.SetBool("Charged", true);
            }
            else
            {
                ui_animator.SetBool("Charged", false);
            }
        }
        else
        {
            ui_slider.value = 0;
        }

        ui.enabled = current_charge_timer > 0 ? true : false;
    }

    IEnumerator AttackAction()
    {
        // Swing either left or right
        anim.SetTrigger("EndSwing");
        IsAttacking = true;
        main_damage_trigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);

        main_damage_trigger.canAttack = false;
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);

        DeactivateCooldownMaterials();
        IsAttacking = false;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        enabled = false;
        ui.enabled = false;
        StopAllCoroutines();
        ResetAxeAttack();

        ColliderToggle(true);
        ui_sprite.gameObject.SetActive(false);
        base.OnNodeDetatch(pointAttachedTo);
    }
}
