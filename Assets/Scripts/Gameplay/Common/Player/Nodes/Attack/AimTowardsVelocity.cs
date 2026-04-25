using UnityEngine;

public class AimTowardsVelocity : MonoBehaviour
{
    private Rigidbody rb;

    private void OnEnable()
    {
        rb = GetComponentInParent<Rigidbody>();
    }

    private void Update()
    {
        Vector3 velocity = rb.linearVelocity;

        if (velocity.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(velocity);
        }
    }
}
