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
        if (doOnce)
        {
            doOnce = false;
            ouchyTrigger.canAttack = false;
        }
    }
}
