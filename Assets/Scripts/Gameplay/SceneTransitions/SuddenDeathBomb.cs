using UnityEngine;

public class SuddenDeathBomb : MonoBehaviour
{
    public float ExplosionTime;
    public float RandomSpinSpeed;
    public float AdditionalGravityForce;
    [SerializeField] FMODUnity.EventReference ExplosionEvent;

    [HideInInspector] public Rigidbody Rb;
    private Collider col;
    private MeshRenderer mesh;

    [SerializeField]
    private MeshRenderer Fuse;
    [SerializeField]
    private ParticleSystem explosionSystem;



    private DamageTrigger explosion;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        mesh = GetComponent<MeshRenderer>();

        explosion = GetComponentInChildren<DamageTrigger>();

        transform.GetChild(0).gameObject.SetActive(false);
    }

    public void ActivateBomb()
    {
        Rb.constraints = RigidbodyConstraints.None;
        col.enabled = true;
        mesh.enabled = true;
        Fuse.enabled = true;
        explosionSystem.Stop();

        Rb.angularVelocity = new Vector3(
            Random.Range(0, RandomSpinSpeed),
            Random.Range(0, RandomSpinSpeed),
            Random.Range(0, RandomSpinSpeed));

        transform.GetChild(0).gameObject.SetActive(false);
    }

    public void ExplodeBomb()
    {
        Rb.constraints = RigidbodyConstraints.FreezePosition;
        col.enabled = false;
        mesh.enabled = false;
        Fuse.enabled = false;
        explosionSystem.Play();

        explosion.canAttack = true;
        explosion.doOnce = true;
        transform.GetChild(0).gameObject.SetActive(true);

        Invoke("DeactivateBomb", ExplosionTime);
    }

    private void DeactivateBomb()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Foreground")
            && !collision.gameObject.CompareTag("ForegroundWall"))
        {
            if (mesh.enabled)
            {
                FMODUnity.RuntimeManager.PlayOneShot(ExplosionEvent);
            }
            ExplodeBomb();
        }
    }

    private void Update()
    {
        if (AdditionalGravityForce != 0)
        {
            Rb.AddForce(Vector3.down * AdditionalGravityForce * Time.deltaTime, ForceMode.Force);
        }
    }
}
