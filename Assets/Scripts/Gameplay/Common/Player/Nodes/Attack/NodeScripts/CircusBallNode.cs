using UnityEngine;
using UnityEngine.UI;

public class CircusBallNode : BasePlayerAttackNode
{
    [SerializeField] private float throwForce;

    [SerializeField] private float throwTime;

    private bool throw_activated;
    private float current_throw_timer;

    private Rect ui_arrow_size;

    private Canvas ui;
    private RectTransform ui_sprite;
    private RectTransform ui_mask;
    private AttachNodeManager nodeManager;

    [SerializeField]
    private BasePlayerAttackNode dudArm;

    public override void Awake()
    {
        GetComponent<MeshRenderer>().material.color = Random.ColorHSV(0, 1, 1, 1, 1, 1);

        ui = GetComponentInChildren<Canvas>();
        ui_mask = ui.GetComponentInChildren<Mask>().rectTransform;
        ui_sprite = ui_mask.GetChild(0).GetComponent<RectTransform>();

        ui_arrow_size = ui_sprite.rect;
    }

    public override void OnNodeDetatch(AttachNodeManager.AttachPoint pointDetachedFrom)
    {
        throw_activated = false;
        current_throw_timer = 0;
        ui_mask.sizeDelta = new Vector2(0, 0);

        base.OnNodeDetatch(pointDetachedFrom);
        
        
    }

    public override void OnAttack(bool input)
    {
        base.OnAttack(input);
        throw_activated = input;

        if (input)
            enabled = true;
            nodeManager = GetComponentInParent<AttachNodeManager>();
            transform.LookAt(transform.position + nodeManager.transform.forward);
    }

    private void Update()
    {
        // If the player's attack input is held down, start a timer for throwing the ball
        // Do not detach the ball from the player until their throw is fully charged
        if (!throw_activated)
        {
            if (current_throw_timer > 0)
                current_throw_timer -= Time.deltaTime;

            if (current_throw_timer >= throwTime)
            {
                ThrowBall();
                throw_activated = false;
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
                current_throw_timer / throwTime));
        }
        else
            ui_mask.sizeDelta = new Vector2(0, 0);
    }

    private void ThrowBall()
    {
        nodeManager = GetComponentInParent<AttachNodeManager>();
        nodeManager.DetachNode(this);
        //nodeManager.AttachNode(, Instantiate(dudArm), false);

        GetComponentInParent<Rigidbody>().AddForce(nodeManager.transform.forward * throwForce, ForceMode.VelocityChange);
        this.enabled = false;
    }
}
