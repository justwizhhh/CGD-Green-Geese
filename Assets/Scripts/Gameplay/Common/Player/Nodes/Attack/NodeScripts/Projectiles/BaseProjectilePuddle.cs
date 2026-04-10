using System.Collections;
using UnityEngine;

public class PaintPuddle : MonoBehaviour
{
    // -----------------------------
    //
    // Generic base class for the VFX splat objects created when projectiles collide with something or another player
    //
    // -----------------------------

    public float ShrinkDelay;
    public float ShrinkSpeed;

    public FMODUnity.EventReference splatevent;

    protected bool can_shrink = false;

    protected MeshRenderer mesh;

    private void Awake()
    {
        mesh = GetComponentInChildren<MeshRenderer>();
    }

    private void OnEnable()
    {
        // Assign random transparency to the puddle
        mesh.material.SetColor("_BaseColor", new Color(1, 1, 1, Random.Range(0.75f, 1f)));
        
        FMOD.Studio.EventInstance splat = FMODUnity.RuntimeManager.CreateInstance(splatevent);
        splat.start();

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
        // Make the puddle disappear by shrinking over time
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
