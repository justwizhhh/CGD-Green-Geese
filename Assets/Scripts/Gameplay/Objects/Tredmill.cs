using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using System.Collections.Generic;

public class Tredmill : MonoBehaviour
{
    [SerializeField]
    //Force to throw object
    public int forceAmmount;

    [SerializeField]
    //To say if it should turn on and off again
    public bool onOffTimer;
    //Rate it should turn on and off
    public float repeatRate;

    private List<Rigidbody> whatOnTreadmill = new List<Rigidbody>(); 

    //is this activated or not?
    public bool activated = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //if onTimer is set to true, then calls TurnOnOff function every (repeatRate) seconds
        if (onOffTimer)
        {
            InvokeRepeating("TurnOnOff", 0, repeatRate);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //If whatOnTreadmill isnt null
        if(whatOnTreadmill != null)
        {
            //add force to the rigid bodies of the objects in the array
            foreach (Rigidbody current in whatOnTreadmill)
            {
                current.AddForce(gameObject.transform.forward * forceAmmount, ForceMode.Force);
            }
        }
    }

    //Sets activated to not activated
    private void TurnOnOff()
    {
        activated = !activated;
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
            Debug.Log("Exiting");
            whatOnTreadmill.Remove(rb);
        }
    }
}
