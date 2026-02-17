using UnityEngine;

public class MenuSpinningDiorama : MonoBehaviour
{
    public float SpinSpeed;

    private void Update()
    {
        transform.eulerAngles += new Vector3(0, SpinSpeed * Time.deltaTime, 0);
    }
}
