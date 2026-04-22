using UnityEngine;

public class BaseProjectile : MonoBehaviour
{
    // -----------------------------
    //
    // Generic base class for projectiles instantiated by shooter-type weapon nodes in the game
    //
    // -----------------------------

    [Space(10)]
    public float MaxSpawnDistance;
    public float ShootForce;
    public GameObject CollisionPool;
    public bool ForceSpawnCollisionPool;
    public FMODUnity.EventReference f_despawnSound;

    private Vector3 startPos;

    [HideInInspector] public DamageTrigger damage_trigger;
    private ParticleSystem particles;
    private Rigidbody rb;
    
    private void Awake()
    {
        damage_trigger = GetComponentInChildren<DamageTrigger>();
        particles = GetComponentInChildren<ParticleSystem>();
        rb = GetComponent<Rigidbody>();
    }

    public virtual void OnEnable()
    {
        startPos = transform.position;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(transform.forward * ShootForce, ForceMode.Impulse);

        damage_trigger.canAttack = true;
        damage_trigger.HitCollisionEvent.AddListener(Explode);
    }

    private void OnDisable()
    {
        damage_trigger.HitCollisionEvent.RemoveListener(Explode);
    }

    public virtual void Update()
    {
        if (Vector3.Distance(startPos, gameObject.transform.position) > MaxSpawnDistance)
        {
            if (ForceSpawnCollisionPool)
            {
                SpawnCollisionPool();
            }

            Destroy();
        }
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        if ((other.gameObject.layer == LayerMask.NameToLayer("Foreground")
            || other.gameObject.GetComponent<IAttackReciever>() != null
            || other.gameObject.CompareTag("Player"))
            && other.gameObject.GetComponent<BaseProjectile>() != null)
        {
            Explode();
        }
    }

    private void Explode()
    {
        SpawnCollisionPool();
        Destroy();
    }

    protected void SpawnCollisionPool()
    {
        if (CollisionPool != null)
        {
            RaycastHit[] flat_ground_check = Physics.RaycastAll(rb.position + Vector3.up, Vector3.down);
            foreach (RaycastHit hit in flat_ground_check)
            {
                if (hit.rigidbody == rb)
                    continue;

                // Check to see if the floor is flat enough to create an after-effect pool by comparing the Dot Product
                if (Vector3.Dot(hit.normal, Vector3.up) > 0.5f)
                {
                    GameObject new_pool = Instantiate(CollisionPool);

                    new_pool.transform.position = hit.point;
                    new_pool.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                    new_pool.transform.Rotate(new Vector3(0, Random.Range(0, 360), 0));

                    break;
                }
            }
        }
    }

    protected void Destroy()
    {
        Invoke("DelayedSoundEffect", Random.Range(0.0f, 0.2f));

        if (particles != null)
        {
            particles.Play();
            particles.transform.SetParent(null);
            particles.transform.position = transform.position;
        }

        gameObject.SetActive(false);
    }

    private void DelayedSoundEffect()
    {
        FMODUnity.RuntimeManager.PlayOneShot(f_despawnSound);
    }
}
