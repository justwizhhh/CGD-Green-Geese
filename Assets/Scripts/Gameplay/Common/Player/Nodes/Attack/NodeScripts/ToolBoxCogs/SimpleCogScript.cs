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

    void Awake()
    {
        StartCoroutine("Despawn");
        ouchyTrigger.canAttack = false;
    }

    IEnumerator Despawn()
    {
        ouchyTrigger.canAttack = false;
        gameObject.SetActive(false);
        yield return new WaitForSeconds(DespawnTime);
    }

    public void OnTriggerExit(Collider other)
    {
        if (doOnce)
        {
            doOnce = false;
            ouchyTrigger.canAttack = true;
        }
    }
}
