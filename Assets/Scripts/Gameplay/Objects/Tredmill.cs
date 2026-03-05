using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;

public class Tredmill : MonoBehaviour
{
    [SerializeField]
    bool isJumpPad;

    //
    //Public variables
    //  
    [HideInInspector] public int SpeedIndex = 0;

    [HideInInspector] public int forceAmount;

    [HideInInspector] public int DirectionIndex = 0;

    //
    //Private variables
    //

    //stores what is currently on the tredmil
    private List<Rigidbody> whatOnTreadmill = new List<Rigidbody>();
    //is this activated or not?
    private bool activated = true;
    private Vector3 matOffset;
    private Vector3 offsetAdd = new Vector3(0,0,0);
    private float trednum = 2.4f;
    private float tredSpeed = 0.01f;

    private bool bounceOnce = true;
    private Animator anim;



    //
    //Hidden variables
    //

    [SerializeField]
    //To say if it should turn on and off again
    public bool TurnsOnOff;
    //Rate it should turn on and off
    [HideInInspector] public float repeatRate = 1;
    [HideInInspector] public Material material;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //set tred speed and force amount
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

        //if not jump pad set direction and speed
        if (!isJumpPad)
        {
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
        }
        else if (isJumpPad)
        {
            anim = GetComponentInChildren<Animator>();
            if (anim == null)
                anim = GetComponent<Animator>();
        }




        //if onTimer is set to true, then calls TurnOnOff function every (repeatRate) seconds
        if (TurnsOnOff)
        {
            InvokeRepeating("TurnOnOff", 0, repeatRate);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //If whatOnTreadmill isnt null
        if (whatOnTreadmill != null)
        {
            //add force to the rigid bodies of the objects in the array
            foreach (Rigidbody current in whatOnTreadmill)
            {
                if(!isJumpPad)
                {
                    current.AddForce(gameObject.transform.forward * forceAmount, ForceMode.Force);
                }
                else if (bounceOnce && isJumpPad && activated)
                {
                    bounceOnce = false;
                    current.AddForce(gameObject.transform.up * forceAmount, ForceMode.Impulse);
                    anim.SetTrigger("Activate");
                    UnityEngine.Debug.Log("JUMPPAD");

                }
            }
        }
    }

    //Sets activated to not activated
    private void TurnOnOff()
    {
        activated = !activated;
    }

    private void MoveTredmill()
    {
        if (activated)
        {
            matOffset = matOffset + offsetAdd;
            
            if (matOffset.z > trednum || matOffset.x > trednum || matOffset.z < trednum*-1 || matOffset.x < trednum*-1)
            {
                matOffset = new Vector3(0, 0, 0);
            }

            material.SetVector("_AnimationOffset", matOffset);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = null;
        foreach (Collider child in other.transform.GetComponentsInParent<Collider>())
        {
            child.transform.TryGetComponent(out player);
        }

        if (player != null)
        {
            //Gets rigidbody of the parent of colliding object
            Rigidbody player_rb = other.GetComponentInParent<Rigidbody>();
            //if the array isnt null, and doesnt contain the new object's rigidbody
            if (whatOnTreadmill != null && !whatOnTreadmill.Contains(player_rb))
            {
                //add rigidbody
                whatOnTreadmill.Add(player_rb);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerController player = null;
        foreach (Collider child in other.transform.GetComponentsInParent<Collider>())
        {
            child.transform.TryGetComponent(out player);
        }

        if (player != null)
        {
            if (isJumpPad)
                bounceOnce = true;
            //get rigid body of parent of colliding object
            Rigidbody player_rb = other.GetComponentInParent<Rigidbody>();
            //if list isnt null, and does contain collider rigid body
            if (whatOnTreadmill != null && whatOnTreadmill.Contains(player_rb))
            {
                //remove from list
                whatOnTreadmill.Remove(player_rb);
            }
        }
    }
}
