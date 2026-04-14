using System.Collections;
using UnityEngine;

public class SimpleCogScript : MonoBehaviour
{
    [SerializeField]
    //time befoer despawning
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
        
        //reset do once set ouchy trigger to false, start coroutine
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
        //wait for despawn time
        yield return new WaitForSeconds(DespawnTime);
        damageTrigger.canAttack = false;
        gameObject.SetActive(false);
    }

    public void OnTriggerExit(Collider other)
    {
        //first time you exit trigger turn do once off, turn attack trigger on (so it doesnt hurt you when you put the cog down)
        if (doOnce)
        {
            damageTrigger.canAttack = true;
            doOnce = false;
        }
    }
}
