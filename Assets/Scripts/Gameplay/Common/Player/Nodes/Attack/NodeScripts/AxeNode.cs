using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AxeNode : BasePlayerAttackNode
{
    [SerializeField] private float chargeTime;

    [SerializeField]
    private DamageTrigger damageTrigger;

    [SerializeField]
    private float attackDuration;
    [SerializeField]
    private float coolDownDuration;

    private bool charge_activated;
    private float current_charge_timer;
    private bool swing_start_activated;

    private Rect ui_arrow_size;

    private Canvas ui;
    private RectTransform ui_sprite;
    private RectTransform ui_mask;

    public override void Awake()
    {
        base.Awake();
        
        ui = GetComponentInChildren<Canvas>();
        ui_mask = ui.GetComponentInChildren<Mask>().rectTransform;
        ui_sprite = ui_mask.GetChild(0).GetComponent<RectTransform>();

        ui_arrow_size = ui_sprite.rect;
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
        ui_mask.sizeDelta = new Vector2(0, 0);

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
        anim.SetTrigger("Reset");
        swing_start_activated = false;

        ColliderToggle(false);
    }

    public override void OnAttack(bool input)
    {
        base.OnAttack(input);
        charge_activated = input;
    }

    private void Update()
    {
        if (!charge_activated)
        {
            if (current_charge_timer >= chargeTime)
            {
                StartCoroutine("AttackAction");
                charge_activated = false;
                current_charge_timer = 0;
            }
            else
            {
                current_charge_timer = 0;
            }

            anim.SetBool("IsSwinging", false);
            swing_start_activated = false;
        }
        else
        {
            current_charge_timer += Time.deltaTime;

            if (!swing_start_activated)
            {
                anim.SetBool("IsSwinging", true);
                swing_start_activated = true;
            }
        }

        // Position the UI arrow in the axe's charging direction
        if (current_charge_timer > 0)
        {
            ui_mask.sizeDelta = new Vector2(ui_arrow_size.width,
                Mathf.Lerp(
                0,
                ui_arrow_size.height,
                current_charge_timer / chargeTime));
        }
        else
        {
            ui_mask.sizeDelta = Vector2.zero;
        } 
    }

    IEnumerator AttackAction()
    {
        // Swing either left or right
        anim.SetTrigger("EndSwing");
        IsAttacking = true;
        damageTrigger.canAttack = true;
        yield return new WaitForSeconds(attackDuration);
        damageTrigger.canAttack = false;
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        enabled = false;
        StopAllCoroutines();

        ResetAxeAttack();

        ColliderToggle(true);
        base.OnNodeDetatch(pointAttachedTo);
    }
}
