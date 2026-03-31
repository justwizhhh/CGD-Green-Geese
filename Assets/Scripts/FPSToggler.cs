using UnityEngine;

public class FPSToggler : MonoBehaviour
{
    public int TargetFramerate;

    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = TargetFramerate;
    }
}
