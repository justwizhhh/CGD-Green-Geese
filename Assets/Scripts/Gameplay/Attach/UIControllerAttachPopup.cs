using UnityEngine;
using UnityEngine.UI;

public class UIControllerAttachPopup : MonoBehaviour
{
    [HideInInspector] public Transform boundObject;
    [SerializeField] private Slider[] sliders;


    private void LateUpdate()
    {
        transform.position = boundObject.position;
        if (Camera.main != null)
        {
            transform.LookAt(Camera.main.transform.position);
        }
    }

    public void PopulateSliderValue(int sliderNum, float val) 
    {
        if (sliders.Length > sliderNum)
        {
            Debug.Log($"Tried to access out of bounds controller slider! {gameObject.name}");
            return;
        }
        sliders[sliderNum].value = val;
    }
}
