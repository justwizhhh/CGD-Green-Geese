using UnityEngine;

public class CircusBallNode : BasePlayerAttackNode
{
    [SerializeField] private float throwForce;

    private void Awake()
    {
        GetComponent<MeshRenderer>().material.color = Random.ColorHSV(0, 1, 1, 1, 1, 1);
    }

    public override void OnAttack(bool input)
    {
        base.OnAttack(input);
        if (input == true)
        {
            AttachNodeManager nodeManager = GetComponentInParent<AttachNodeManager>();

            nodeManager.DetachNode(this);

            GetComponentInParent<Rigidbody>().AddForce(nodeManager.transform.forward * throwForce, ForceMode.VelocityChange);
        }
    }
}
