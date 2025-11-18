using UnityEngine;
using UnityEngine.UI;

public class UIControllerAttachPopup : MonoBehaviour
{
    [HideInInspector] public Transform boundObject;
    [SerializeField] private Slider[] sliders;
    [SerializeField] private Vector3 positionOffset = new Vector3(0,1,0);

    private Transform target_camera;

    private void OnEnable()
    {
        target_camera = GetComponentInParent<PlayerController>().cam;
    }

    private void LateUpdate()
    {
        if (boundObject == null)
            return;
        transform.position = boundObject.position + positionOffset;
        if (target_camera != null)
        {
            transform.LookAt(target_camera.position);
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
