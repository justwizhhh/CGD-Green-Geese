using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PetrolPumpPuddle : MonoBehaviour
{
    public float ShrinkDelay;
    public float ShrinkSpeed;

    private bool can_shrink = false;

    protected List<PlayerController> containing_players = new List<PlayerController>();

    //on enable set a timer for shrink
    private void OnEnable()
    {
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

    // ------------------------------------
    //
    // This keeps track of which players the puddle should apply damage to
    //
    // ------------------------------------
    private void OnCollisionEnter(Collision collision)
    {
       
        PlayerController player;
        //gets player from game object colliding
        collision.gameObject.TryGetComponent(out player);
        //if it gets a player
        if (player != null)
        {
            //adds player to containing players
            containing_players.Add(player);
        }
        
    }

    //when something exits
    private void OnCollisionExit(Collision collision)
    {
        
        //looks to see if its a player
        PlayerController player;
        collision.gameObject.TryGetComponent(out player);
        //if it gets a player
        if (player != null)
        {
            //removes players from array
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
