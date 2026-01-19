using System.Collections;
using UnityEngine;

public class SimpleCogScript : MonoBehaviour
{
    [SerializeField]
    //time befoer despawning
    public float DespawnTime;

    private bool doOnce = true;

    [SerializeField]
    private DamageTrigger ouchyTrigger;
    private void OnEnable()
    {
        //reset do once set ouchy trigger to false, start coroutine
        doOnce = true;
        ouchyTrigger.canAttack = false;
        StartCoroutine("Despawn");
    }

    IEnumerator Despawn()
    {
        //wait for despawn time
        yield return new WaitForSeconds(DespawnTime);
        ouchyTrigger.canAttack = false;
        gameObject.SetActive(false);
    }

    public void OnTriggerExit(Collider other)
    {
        //first time you exit trigger turn do once off, turn attack trigger on (so it doesnt hurt you when you put the cog down)
        if (doOnce)
        {
            ouchyTrigger.canAttack = true;
            doOnce = false;
        }
    }
}
