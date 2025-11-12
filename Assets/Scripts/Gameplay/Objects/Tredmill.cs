using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class Tredmill : MonoBehaviour
{
    [SerializeField]
    public int forceAmmount;

    [SerializeField]
    public bool onTimer;
    public float repeatRate;

    public bool activated = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (onTimer)
        {
            InvokeRepeating("TurnOnOff", 0, repeatRate);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void TurnOnOff()
    {
        activated = !activated;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<IAttackReciever>() != null && activated)
        {
            other.gameObject.GetComponent<Rigidbody>().AddForce(gameObject.transform.forward * forceAmmount, ForceMode.Force);
        }
    }
}
