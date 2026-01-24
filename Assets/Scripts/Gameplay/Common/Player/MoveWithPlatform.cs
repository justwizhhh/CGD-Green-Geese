using UnityEngine;

public class MoveWithPlatform : MonoBehaviour
{
    private Transform rbody;
    private bool isOnPlatform;
    private Transform platformRBody;
    private Vector3 lastPlatformPosition;

    private void Awake()
    {
        rbody = GetComponent<Transform>();
    }


    private void FixedUpdate()
    {
        if (isOnPlatform)
        {
            Vector3 deltaPosition = platformRBody.position - lastPlatformPosition;
            rbody.position = rbody.position + deltaPosition;
            lastPlatformPosition = platformRBody.position;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "MovingPlatform")
        {
            platformRBody = collision.gameObject.GetComponent<Transform>();
            lastPlatformPosition = platformRBody.position;
            isOnPlatform = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.tag == "MovingPlatform")
        {
            isOnPlatform = false;
            platformRBody = null;
        }
    }
}
