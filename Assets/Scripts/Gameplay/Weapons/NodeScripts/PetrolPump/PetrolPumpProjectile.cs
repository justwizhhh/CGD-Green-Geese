using UnityEngine;

public class PetrolPumpProjectile : MonoBehaviour
{
    public float ShootForce;
    public GameObject PetrolPool;
    
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(transform.forward * ShootForce, ForceMode.Impulse);
    }

    private void OnTriggerEnter(UnityEngine.Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Foreground"))
        {
            //GameObject new_pool = Instantiate(PetrolPool);
            //new_pool.transform.position = transform.position;
            
            gameObject.SetActive(false);
        }
    }
}
