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
            RaycastHit[] flat_ground_check = Physics.RaycastAll(rb.position + Vector3.up, Vector3.down);
            foreach (RaycastHit hit in flat_ground_check)
            {
                if (hit.rigidbody == rb)
                    continue;

                if (Vector3.Dot(hit.normal, Vector3.up) > 0.5f)
                {
                    GameObject new_pool = Instantiate(PetrolPool);

                    new_pool.transform.position = hit.point;
                    new_pool.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

                    break;
                }
            }

            gameObject.SetActive(false);
        }
    }
}
