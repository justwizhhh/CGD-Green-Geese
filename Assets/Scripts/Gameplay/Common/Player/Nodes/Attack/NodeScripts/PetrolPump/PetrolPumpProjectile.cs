using Unity.VisualScripting;
using UnityEngine;

public class PetrolPumpProjectile : MonoBehaviour
{
    //force down is for paint ball so it doesnt float forever (gravity is turned off for it)
    public bool forceDown;

    public float ShootForce;
    public GameObject PetrolPool;

    public DamageTrigger DT;

    private Vector3 startPos;

    public float Restriction;
    
    private Rigidbody rb;
    //on awake get rigid body
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    //on enable set linear velocity and add a force to it
    private void OnEnable()
    {
        startPos = transform.position;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(transform.forward * ShootForce, ForceMode.Impulse);

        if (forceDown)
        {
            rb.AddForce(0,-2,0, ForceMode.Impulse);
        }
    }

    private void Update()
    {
        if (Vector3.Distance(startPos, gameObject.transform.position) > Restriction)
        {
            gameObject.SetActive(false);
        }
    }

    //when colliding with something
    private void OnTriggerEnter(Collider other)
    {
        /*if (other.GetComponent<IAttackReciever>() != null)
        {
            DT.canAttack = true;
            gameObject.SetActive(false);
        }*/


        //if colliding with anything on foreground layer
        if (other.gameObject.layer == LayerMask.NameToLayer("Foreground") || other.GetComponent<IAttackReciever>() != null)
        {
            DT.canAttack = true;
            //raycast to make sure ground is flat
            RaycastHit[] flat_ground_check = Physics.RaycastAll(rb.position + Vector3.up, Vector3.down);
            //for each cast
            foreach (RaycastHit hit in flat_ground_check)
            {
                //if hits rigidbody continue
                if (hit.rigidbody == rb)
                    continue;

                //i dont know what this does, james please specify
                if (Vector3.Dot(hit.normal, Vector3.up) > 0.5f)
                {
                    GameObject new_pool = Instantiate(PetrolPool);

                    new_pool.transform.position = hit.point;
                    new_pool.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

                    break;
                }
            }

            //set game object to not active
            gameObject.SetActive(false);
        }
    }
}
