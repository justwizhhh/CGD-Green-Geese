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

    //
    //Public variables
    //

    //Force to throw object
    public Material material;
    [HideInInspector] public int SpeedIndex = 0;
    [HideInInspector] public string[] Speed = new string[] { "Fast", "Medium", "Slow" };
    [HideInInspector] public int forceAmount;

    [HideInInspector] public int DirectionIndex = 0;
    [HideInInspector] public string[] Direction = new string[] { "North", "East", "South", "West" };

    //
    //Private variables
    //

    //stores what is currently on the tredmil
    private List<Rigidbody> whatOnTreadmill = new List<Rigidbody>();
    //is this activated or not?
    private bool activated = true;
    private Vector3 matOffset;
    private float trednum = 2.4f;
    private float tredSpeed = 0.01f;
    


    //
    //Hidden variables
    //

    [SerializeField]
    //To say if it should turn on and off again
    public bool TurnsOnOff;
    //Rate it should turn on and off
    [HideInInspector] public float repeatRate = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

        //if onTimer is set to true, then calls TurnOnOff function every (repeatRate) seconds
        if (TurnsOnOff)
        {
            InvokeRepeating("TurnOnOff", 0, repeatRate);
        }

        InvokeRepeating("MoveTredmill", 0, tredSpeed);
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
                current.AddForce(gameObject.transform.forward * forceAmount, ForceMode.Force);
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
            matOffset = new Vector3(matOffset.x, matOffset.y, Mathf.Clamp(matOffset.z + 0.1f,0 ,trednum));
            if (matOffset.z == trednum)
            {
                matOffset = new Vector3(0, 0, 0);
            }
            material.SetVector("_AnimationOffset", new Vector3(matOffset.x, matOffset.y, matOffset.z));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Gets rigidbody of the parent of colliding object
        Rigidbody rb = other.GetComponentInParent<Rigidbody>();
        //if the array isnt null, and doesnt contain the new object's rigidbody
        if (whatOnTreadmill != null && !whatOnTreadmill.Contains(rb))
        {
            //add rigidbody
            whatOnTreadmill.Add(rb);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //get rigid body of parent of colliding object
        Rigidbody rb = other.GetComponentInParent<Rigidbody>();
        //if list isnt null, and does contain collider rigid body
        if (whatOnTreadmill != null && whatOnTreadmill.Contains(rb))
        {
            //remove from list
            whatOnTreadmill.Remove(rb);
        }
    }
}
