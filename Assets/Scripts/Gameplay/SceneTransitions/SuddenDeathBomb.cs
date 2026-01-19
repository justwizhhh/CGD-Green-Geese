using UnityEngine;

public class SuddenDeathBomb : MonoBehaviour
{
    public float ExplosionTime;
    
    [HideInInspector] public Rigidbody Rb;
    private Collider col;
    private MeshRenderer mesh;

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

        transform.GetChild(0).gameObject.SetActive(false);
    }

    public void ExplodeBomb()
    {
        Rb.constraints = RigidbodyConstraints.FreezePosition;
        col.enabled = false;
        mesh.enabled = false;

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
            ExplodeBomb();
        }
    }
}
