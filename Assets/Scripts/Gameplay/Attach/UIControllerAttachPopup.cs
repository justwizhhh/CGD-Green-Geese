using UnityEngine;
using UnityEngine.UI;

public class UIControllerAttachPopup : MonoBehaviour
{
    [HideInInspector] public Transform boundObject;
    [SerializeField] private Slider[] sliders;
    [SerializeField] private Vector3 positionOffset = new Vector3(0,1,0);


    private void LateUpdate()
    {
        if (boundObject == null)
            return;
        transform.position = boundObject.position + positionOffset;
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform.position);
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
