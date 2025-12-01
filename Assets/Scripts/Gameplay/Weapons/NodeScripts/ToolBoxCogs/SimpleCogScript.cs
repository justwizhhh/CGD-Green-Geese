using System.Collections;
using UnityEngine;

public class SimpleCogScript : MonoBehaviour
{
    [SerializeField]
    //time befoer despawning
    public float DespawnTime;

    void OnAwake()
    {
        StartCoroutine("Despawn");
    }

    IEnumerator Despawn()
    {
        yield return new WaitForSeconds(DespawnTime);
        gameObject.SetActive(false);
    }
}
