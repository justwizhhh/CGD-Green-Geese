using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private float waitTime;

    [SerializeField]
    private Transform platform;

    [SerializeField]
    private GameObject[] checkpoint;
    private int currentTarget = 1;

    private List<Rigidbody> whatOnPlatform = new List<Rigidbody>();

    void Start()
    {
        transform.position = checkpoint[0].transform.position;
        Debug.Log("Start");
        StartCoroutine(MovePlatform());
    }

    private IEnumerator MovePlatform()
    {
        while (true)
        {
            Debug.Log("Moving");
            while ((checkpoint[currentTarget].transform.position - transform.position).sqrMagnitude > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, checkpoint[currentTarget].transform.position, moveSpeed * Time.deltaTime);
                yield return null;
            }
            currentTarget++;

            if (currentTarget == checkpoint.Length)
            {
                currentTarget = 0;
            }

            yield return new WaitForSeconds(waitTime);
        }
    }

}
