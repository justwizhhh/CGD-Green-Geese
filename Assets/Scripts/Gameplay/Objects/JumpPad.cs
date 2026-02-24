using System.Collections;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] private float jumpForce = 10;
    [SerializeField] private float cooldownTime = 0.5f;

    private Animator anim;
    private bool bouncing = false;
    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (bouncing)
            return;

        //Gets rigidbody of the parent of colliding object
        Rigidbody rb = other.GetComponentInParent<Rigidbody>();

        if (rb == null)
            return;

        rb.AddForce(gameObject.transform.up * jumpForce, ForceMode.VelocityChange);
        bouncing = true;
        StartCoroutine(BounceCooldown());
    }

    private IEnumerator BounceCooldown()
    {
        anim.SetTrigger("Activate");
        yield return new WaitForSeconds(cooldownTime);
        bouncing = false;
    }
}
