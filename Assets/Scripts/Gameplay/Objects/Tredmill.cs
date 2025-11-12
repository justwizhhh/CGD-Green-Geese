using UnityEngine;

public class Tredmill : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<IAttackReciever>() != null)
        {
            other.gameObject.GetComponent<Rigidbody>().AddForce(gameObject.transform.forward * 100, ForceMode.Force);
        }
    }
}
