using UnityEngine;

public class MenuSpinningDiorama : MonoBehaviour
{
    public float SpinSpeed;

    private void Update()
    {
        transform.eulerAngles += new Vector3(0, SpinSpeed * Time.deltaTime, 0);
    }

    public void SetRandomRotation()
    {
        transform.eulerAngles = new Vector3(
            transform.eulerAngles.x, 
            Random.Range(0, 360),
            transform.eulerAngles.z);
    }
}
