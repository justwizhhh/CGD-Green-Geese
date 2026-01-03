using UnityEngine;

public class CircusBallNode : BasePlayerAttackNode
{
    [SerializeField] private float throwForce;

    [SerializeField] private float throwTime;
    [SerializeField] private float throwUIPullbackPos;

    private bool throw_activated;
    private float current_throw_timer;

    private Transform ui;
    private Transform ui_sprite;
    private Transform ui_mask;

    private void Awake()
    {
        GetComponent<MeshRenderer>().material.color = Random.ColorHSV(0, 1, 1, 1, 1, 1);

        ui_sprite = GetComponentInChildren<SpriteRenderer>().transform;
        ui_mask = GetComponentInChildren<SpriteMask>().transform;
        ui = ui_sprite.parent;
    }

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        AttachNodeManager nodeManager = GetComponentInParent<AttachNodeManager>();
        ui.transform.LookAt(transform.position + nodeManager.transform.forward);

        base.OnNodeActive(pointAttachedTo);
    }

    public override void OnAttack(bool input)
    {
        base.OnAttack(input);
        throw_activated = input;

        if (input)
            enabled = true;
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
            ui_mask.localPosition = new Vector3(0, 0,
            Mathf.Lerp(
                throwUIPullbackPos,
                ui_sprite.localPosition.z,
                current_throw_timer / throwTime));
        }
        else
            ui_mask.localPosition = new Vector3(0, 0, throwUIPullbackPos);
    }

    private void ThrowBall()
    {
        AttachNodeManager nodeManager = GetComponentInParent<AttachNodeManager>();
        nodeManager.DetachNode(this);
        GetComponentInParent<Rigidbody>().AddForce(nodeManager.transform.forward * throwForce, ForceMode.VelocityChange);
        enabled = false;
    }
}
