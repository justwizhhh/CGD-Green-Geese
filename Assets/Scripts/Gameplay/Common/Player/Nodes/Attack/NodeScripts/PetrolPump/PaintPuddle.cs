using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PaintPuddle : MonoBehaviour
{
    public float ShrinkDelay;
    public float ShrinkSpeed;

    private bool can_shrink = false;

    public FMODUnity.EventReference splatevent;

    //on enable set a timer for shrink
    private void OnEnable()
    {
        FMOD.Studio.EventInstance splat = FMODUnity.RuntimeManager.CreateInstance(splatevent);
        splat.start();

        StartCoroutine(ShrinkTimer());
    }

    private IEnumerator ShrinkTimer()
    {
        //im guessing this means wait this numnber of seconds
        yield return new WaitForSeconds(ShrinkDelay);
        //set can shrink to true
        can_shrink = true;
        //stop coroutine
        StopCoroutine(ShrinkTimer());
    }

    private void Update()
    {
        // Make the puddle disappear by shrinking over time
        if (can_shrink)
        {
            //transforms the scale of the puddle to be smaller until scale is 0
            transform.localScale -= new Vector3(ShrinkSpeed * Time.deltaTime, 0, ShrinkSpeed * Time.deltaTime);
            if (transform.localScale.x <= 0)
            {
                //whn 0 destroy itself
                Destroy(gameObject);
            }
        }
    }
}
