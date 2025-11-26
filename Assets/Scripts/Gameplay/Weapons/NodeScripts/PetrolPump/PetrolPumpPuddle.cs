using System.Collections;
using UnityEngine;

public class PetrolPumpPuddle : MonoBehaviour
{
    public float ShrinkDelay;
    public float ShrinkSpeed;

    private bool can_shrink = false;
    private Vector3 scale_cache;

    private void OnEnable()
    {
        scale_cache = transform.localScale;
        StartCoroutine(ShrinkTimer());
    }

    private IEnumerator ShrinkTimer()
    {
        yield return new WaitForSeconds(ShrinkDelay);
        can_shrink = true;
        StopCoroutine(ShrinkTimer());
    }

    private void Update()
    {
        if (can_shrink)
        {
            transform.localScale -= new Vector3(ShrinkSpeed * Time.deltaTime, 0, ShrinkSpeed * Time.deltaTime);
            if (transform.localScale.x <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
