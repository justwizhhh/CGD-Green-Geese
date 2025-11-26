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

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Foreground"))
        {
            GameObject new_pool = Instantiate(PetrolPool);
            new_pool.transform.position = other.ClosestPoint(transform.position);
            new_pool.transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            
            gameObject.SetActive(false);
        }
    }
}
