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

    private Vector3 current_velocity;
    private Vector3 last_pos;
    private bool push_player_back;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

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
            while ((checkpoint[currentTarget].transform.position - rb.position).sqrMagnitude > 0.01f)
            {
                current_velocity = Vector3.MoveTowards(rb.position, checkpoint[currentTarget].transform.position, moveSpeed * Time.fixedDeltaTime);
                rb.MovePosition(current_velocity);

                last_pos = rb.position;
                yield return new WaitForFixedUpdate();
            }
            currentTarget++;

            if (currentTarget == checkpoint.Length)
            {
                currentTarget = 0;
            }

            push_player_back = true;

            current_velocity = Vector3.zero;
            last_pos = rb.position;

            yield return new WaitForSeconds(waitTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var player = other.gameObject.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.IsPlayerBeingPushed = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        var player = other.gameObject.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            if (push_player_back)
            {
                player.rb.AddForce((rb.position - last_pos) * -1);
                push_player_back = false;
            }
            else
            {
                player.rb.AddForce(rb.position - last_pos);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var player = other.gameObject.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            player.IsPlayerBeingPushed = false;
        }
    }
}
