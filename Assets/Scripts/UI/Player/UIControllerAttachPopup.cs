using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

public class UIControllerAttachPopup : MonoBehaviour
{
    [HideInInspector] public Transform boundUIObject;
    [HideInInspector] public Transform boundNameObject;
    public Slider[] sliders;
    public Image[] currentNodeIcons;
    public TMP_Text newNodeName;
    [SerializeField] private Vector3 positionOffset = new Vector3(0,1,0);

    private CinemachineBrain target_camera;

    private void Awake()
    {
        if (boundNameObject != null)
        {
            boundNameObject.gameObject.SetActive(false);
        }
    }

    public void AssignCamera(CinemachineBrain target)
    {
        target_camera = target;
    }

    private void LateUpdate()
    {
        if (boundUIObject != null
            && target_camera != null)
        {
            transform.position = boundUIObject.position;

            if (boundNameObject != null)
            {
                newNodeName.gameObject.SetActive(true);
                newNodeName.transform.position = target_camera.OutputCamera.WorldToScreenPoint(boundNameObject.position + positionOffset);
            }
            else
            {
                newNodeName.gameObject.SetActive(false);
            }
        }
    }

    public void SetPopupButtonColor(int index, Color newColor)
    {
        sliders[index].GetComponentInChildren<Image>().color = newColor;
    }

    public void SetPopupIcon(int index, Sprite newIcon)
    {
        if (newIcon != null)
        {
            currentNodeIcons[index].sprite = newIcon;
            currentNodeIcons[index].color = Color.white;
        }
        else
        {
            currentNodeIcons[index].color = new Color(1, 1, 1, 0);
        }
    }

    public void SetNewNodeText(string newText)
    {
        newNodeName.SetText(newText);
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
}
