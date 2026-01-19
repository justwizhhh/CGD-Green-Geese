using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PetrolPumpPuddle : MonoBehaviour
{
    public float ShrinkDelay;
    public float ShrinkSpeed;

    private bool can_shrink = false;

    protected List<PlayerController> containing_players = new List<PlayerController>();

    private void OnEnable()
    {
        StartCoroutine(ShrinkTimer());
    }

    private IEnumerator ShrinkTimer()
    {
        yield return new WaitForSeconds(ShrinkDelay);
        can_shrink = true;
        StopCoroutine(ShrinkTimer());
    }

    // ------------------------------------
    //
    // This keeps track of which players the puddle should apply damage to
    //
    // ------------------------------------
    private void OnCollisionEnter(Collision collision)
    {
        PlayerController player;
        collision.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            containing_players.Add(player);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        PlayerController player;
        collision.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            if (containing_players.Contains(player))
            {
                containing_players.Remove(player);
            }
        }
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
