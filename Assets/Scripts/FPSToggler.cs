using UnityEngine;

public class FPSToggler : MonoBehaviour
{
    public int TargetFramerate;

    private void Start()
    {
        Application.targetFrameRate = TargetFramerate;
    }
}
