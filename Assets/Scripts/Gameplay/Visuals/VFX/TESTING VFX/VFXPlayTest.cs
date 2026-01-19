using UnityEngine;

public class VFXPlayTest : MonoBehaviour
{

    public SO_VFXObject so;
    public Transform attached_transform;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VFXManager.VFXInstance.PlayVFX(so, attached_transform.position, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
