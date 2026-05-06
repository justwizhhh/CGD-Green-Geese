using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CircusBallNode : BasePlayerAttackNode
{
    [SerializeField] private float throwForce;
    [SerializeField] private float damageColTime;

    [SerializeField] FMODUnity.EventReference ChargeEvent;
    [SerializeField] FMODUnity.EventReference ThrowEvent;

    private float current_throw_timer;

    private Rect ui_arrow_size;

    private Canvas ui;
    private RectTransform ui_sprite;
    private RectTransform ui_mask;
    private Animator ui_animator;

    private AttachNodeManager nodeManager;
    private DamagePhysics damagePhysics;

    public override void Awake()
    {
        GetComponent<MeshRenderer>().material.SetColor("_BaseColor", Random.ColorHSV(0, 1, 1, 1, 1, 1));
        damagePhysics = GetComponent<DamagePhysics>();

        ui = GetComponentInChildren<Canvas>();
        ui_mask = ui.GetComponentInChildren<Mask>().rectTransform;
        ui_sprite = ui_mask.GetChild(0).GetComponent<RectTransform>();
        ui_animator = ui.GetComponentInChildren<Animator>();

        ui_arrow_size = ui_sprite.rect;

        ui.enabled = false;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        main_damage_trigger.HitCollisionEvent.RemoveListener(DisableDamageTrigger);
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        nodeManager = GetComponentInParent<AttachNodeManager>();
        enabled = true;

        charge_activated = false;
        current_throw_timer = 0;

        DisableDamageTrigger();

        ui.enabled = true;
        ui_sprite.gameObject.SetActive(false);
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        charge_activated = false;
        current_throw_timer = 0;

        ui.enabled = false;
        ui_mask.sizeDelta = new Vector2(0, 0);
        ui_sprite.gameObject.SetActive(false);

        DisableDamageTrigger();

        base.OnNodeDetatch(pointDetachedFrom);
        enabled = false;
    }

    public override void OnAttack(bool input, bool updateChargeTime)
    {
        base.OnAttack(input);
        if (input == false)
            return;

        charge_activated = !charge_activated;

        if (charge_activated)
        {
            ui_sprite.gameObject.SetActive(true);
            FMODUnity.RuntimeManager.PlayOneShot(ChargeEvent);
        }
    }

    private void Update()
    {
        transform.LookAt(transform.position + nodeManager.transform.forward);

        // If the player's attack input is held down, start a timer for throwing the ball
        // Do not detach the ball from the player until their throw is fully charged
        if (!charge_activated)
        {
            if (current_throw_timer > 0)
                current_throw_timer -= Time.deltaTime;

            if (current_throw_timer >= chargeDuration)
            {
                ThrowBall();
                charge_activated = false;
                current_throw_timer = 0;
            }
        }
        else
        {
            current_throw_timer += Time.deltaTime;
        }

        // Position the UI arrow in the shooting direction (AKA the player's forward direction)
        if (current_throw_timer > 0)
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

    private void ThrowBall()
    {
        nodeManager = GetComponentInParent<AttachNodeManager>();
        nodeManager.DetachNode(this);

        ui.enabled = false;
        ui_sprite.gameObject.SetActive(false);

        if (!ThrowEvent.IsNull)
        {
            FMOD.Studio.EventInstance throwSound = FMODUnity.RuntimeManager.CreateInstance(ThrowEvent);
            throwSound.start();
        }

        damagePhysics.enabled = true;
        StartCoroutine(DisableDamageTriggerTimer());

        GetComponentInParent<Rigidbody>().AddForce(nodeManager.transform.forward * throwForce, ForceMode.VelocityChange);
        enabled = false;
    }

    private void DisableDamageTrigger()
    {
        damagePhysics.enabled = false;
        StopCoroutine(DisableDamageTriggerTimer());
    }

    private IEnumerator DisableDamageTriggerTimer()
    {
        yield return new WaitForSeconds(damageColTime);
        DisableDamageTrigger();
    }
}
