using System.Collections;
using UnityEngine;

public class SimpleCogScript : MonoBehaviour
{
    [SerializeField]
    public float DespawnTime;
    public float SpawnForce;
    public float SpawnAngleRange;

    private bool doOnce = true;

    [SerializeField]
    private DamageTrigger damageTrigger;

    private Rigidbody rb;


    public void Initiate(Transform toolbox_transform)
    {
        damageTrigger.canAttack = true;
        rb = GetComponent<Rigidbody>();
        
        doOnce = true;
        damageTrigger.canAttack = false;

        Vector3 dir = Quaternion.AngleAxis(
            Random.Range(0f, SpawnAngleRange),
            Random.onUnitSphere) * toolbox_transform.up;
        rb.AddForce(dir * SpawnForce, ForceMode.Impulse);

        StartCoroutine("Despawn");
    }

    IEnumerator Despawn()
    {
        yield return new WaitForSeconds(DespawnTime);
        damageTrigger.canAttack = false;
        gameObject.SetActive(false);
    }

    public void OnTriggerExit(Collider other)
    {
        // Prevent damaging yourself by only enabling damage collision when the player moves away from it
        if (doOnce)
        {
            damageTrigger.canAttack = true;
            doOnce = false;
        }
    }
}
