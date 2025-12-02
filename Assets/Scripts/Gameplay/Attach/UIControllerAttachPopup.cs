using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class UIControllerAttachPopup : MonoBehaviour
{
    [HideInInspector] public Transform boundObject;
    [SerializeField] private Slider[] sliders;
    [SerializeField] private Vector3 positionOffset = new Vector3(0,1,0);

    private CinemachineBrain target_camera;

    public void AssignCamera(CinemachineBrain target)
    {
        target_camera = target;
        //target_camera = FindFirstObjectByType<CinemachineBrain>(FindObjectsInactive.Include);
    }

    private void LateUpdate()
    {
        if (boundObject != null && target_camera != null)
        {
            transform.position = target_camera.OutputCamera.WorldToScreenPoint(boundObject.position + positionOffset);
        }
    }

    public void PopulateSliderValue(int sliderNum, float val)
    {
        if (sliders.Length <= sliderNum)
        {
            Debug.Log($"Tried to access out of bounds controller slider! {gameObject.name}");
            return;
        }
        sliders[sliderNum].value = val;
    }

    public void SetTransparency(float distance) 
    {
        
    }
}
