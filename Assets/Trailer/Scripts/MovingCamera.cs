using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingCamera : MonoBehaviour
{
    [SerializeField]
    private GameObject LookAtActor;

    [SerializeField]
    private bool UseLookAt = false;

    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private bool UseLerp = false;
    [SerializeField]
    private bool PingPong = false;
    private bool Forwards = true;

    [SerializeField]
    private float waitTime;

    [SerializeField]
    private GameObject[] checkpoint;
    private int currentTarget = 1;


    private List<Rigidbody> whatOnPlatform = new List<Rigidbody>();

    void Start()
    {

        transform.position = checkpoint[0].transform.position;
        StartCoroutine(MovePlatform());
    }

    private IEnumerator MovePlatform()
    {
        while (true)
        {
            //While not at checkpoint
            while ((checkpoint[currentTarget].transform.position - transform.position).sqrMagnitude > 0.01f)
            {
                //if using lerp
                if (!UseLerp)
                {
                    //lerp to that checkpoint
                    transform.position = Vector3.MoveTowards(transform.position, checkpoint[currentTarget].transform.position, moveSpeed * Time.deltaTime);
                }
                else
                {
                    //else move to that checkpoint
                    transform.position = Vector3.Lerp(transform.position, checkpoint[currentTarget].transform.position, moveSpeed * Time.deltaTime);
                }
                yield return null;
            }



            //if not ping ponging
            if (!PingPong)
            {
                //move to next checkpoint
                currentTarget++;
                if (currentTarget == checkpoint.Length)
                {
                    currentTarget = 0;
                }
            }
            else if (PingPong)
            {
                if (Forwards)
                {
                    currentTarget++;
                }
                else if (!Forwards)
                {
                    currentTarget--;
                }
                if (Forwards && currentTarget == checkpoint.Length)
                {
                    currentTarget--;
                    Forwards = false;
                }
                else if (!Forwards && (currentTarget + 1) == 0)
                {
                    currentTarget++;
                    Forwards = true;
                }
            }
            //wait number of seconds given before doing again
            yield return new WaitForSeconds(waitTime);

        }
    }
    private void Update()
    {
        if (UseLookAt && LookAtActor != null)
        {
            transform.LookAt(LookAtActor.transform.position);
        }
        else if (LookAtActor == null)
        {
            Debug.Log("WARNING ASSIGN LOOK AT ACTOR!!!!!!");
        }
    }
}
