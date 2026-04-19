using System.Collections;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
    [SerializeField] private float jumpForce = 10;
    [SerializeField] private float cooldownTime = 0.5f;
    public FMODUnity.EventReference f_bounceEvent;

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

        if (rb.GetComponent<PlayerController>() != null)
        {
            var vel = rb.linearVelocity;
            rb.linearVelocity = new Vector3(vel.x, 0, vel.y);
            rb.position = new Vector3(transform.position.x, rb.position.y, transform.position.z);
            rb.AddForce(gameObject.transform.up * jumpForce, ForceMode.VelocityChange);

            FMODUnity.RuntimeManager.PlayOneShot(f_bounceEvent);

            bouncing = true;
            StartCoroutine(BounceCooldown());
        }
    }

    private IEnumerator BounceCooldown()
    {
        anim.SetTrigger("Activate");
        yield return new WaitForSeconds(cooldownTime);
        bouncing = false;
    }
}
