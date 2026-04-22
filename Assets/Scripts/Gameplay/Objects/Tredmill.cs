using UnityEngine;
using System.Collections.Generic;

public class Tredmill : MonoBehaviour
{
    [HideInInspector] public int SpeedIndex = 0;
    [HideInInspector] public int forceAmount;
    [HideInInspector] public int DirectionIndex = 0;

    // Stores the physics objects that are currently being pushed around by the treadmill
    private List<Rigidbody> whatOnTreadmill = new List<Rigidbody>();
    private bool activated = true;
    private Vector3 matOffset;
    private Vector3 offsetAdd = new Vector3(0,0,0);
    private float trednum = 2.4f;
    private float tredSpeed = 0.01f;

    private Animator anim;

    public bool TurnsOnOff;
    [HideInInspector] public float repeatRate = 1;
    [HideInInspector] public Material material;

    void Start()
    {
        if (SpeedIndex == 0)
        {
            tredSpeed = 0.005f;
            forceAmount = 100;
        }
        else if (SpeedIndex == 1)
        {
            tredSpeed = 0.01f;
            forceAmount = 50;
        }
        else if (SpeedIndex == 2)
        {
            tredSpeed = 0.02f;
            forceAmount = 25;
        }

        InvokeRepeating("MoveTredmill", 0, tredSpeed);
        if (DirectionIndex == 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
            material.SetInt("_Rotation", 0);
            offsetAdd = new Vector3(0, 0, 0.1f);
        }
        else if (DirectionIndex == 1)
        {
            transform.eulerAngles = new Vector3(0, 90, 0);
            material.SetInt("_Rotation", 90);
            offsetAdd = new Vector3(-0.1f, 0, 0);
        }
        else if (DirectionIndex == 2)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
            material.SetInt("_Rotation", 180);
            offsetAdd = new Vector3(0, 0, -0.1f);
        }
        else if (DirectionIndex == 3)
        {
            transform.eulerAngles = new Vector3(0, 270, 0);
            material.SetInt("_Rotation", 270);
            offsetAdd = new Vector3(0.1f, 0, 0);
        }

        // If 'TurnsOnOff' is true, treadmill forces are enabled and disabled on a timer during gameplay
        if (TurnsOnOff)
        {
            InvokeRepeating("TurnOnOff", 0, repeatRate);
        }
    }

    private void MoveTredmill()
    {
        if (activated)
        {
            matOffset = matOffset + offsetAdd;
            if (matOffset.z > trednum || matOffset.x > trednum || matOffset.z < trednum * -1 || matOffset.x < trednum * -1)
            {
                matOffset = new Vector3(0, 0, 0);
            }

            material.SetVector("_AnimationOffset", matOffset);
        }
    }

    void FixedUpdate()
    {
        if (whatOnTreadmill != null)
        {
            foreach (Rigidbody current in whatOnTreadmill)
            {
                current.AddForce(gameObject.transform.forward * forceAmount, ForceMode.Force);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Rigidbody player_rb = other.GetComponentInParent<Rigidbody>();
            if (whatOnTreadmill != null && !whatOnTreadmill.Contains(player_rb))
            {
                player.IsPlayerBeingPushed = true;
                whatOnTreadmill.Add(player_rb);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (whatOnTreadmill != null && whatOnTreadmill.Contains(other.attachedRigidbody))
        {
            whatOnTreadmill.Remove(other.attachedRigidbody);

            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.IsPlayerBeingPushed = false;
            }
        }
    }
}
