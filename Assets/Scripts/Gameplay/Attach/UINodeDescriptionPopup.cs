using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UINodeDescriptionPopup : MonoBehaviour
{
    [HideInInspector] public Transform boundObject;
    public TextMeshProUGUI title;
    public TextMeshProUGUI description;
    public TextMeshProUGUI ability_score;

    [SerializeField] private GameObject[] backgrounds;
    [SerializeField] private Vector3 positionOffset;

    public void PopulateUI(DescriptionData data) 
    {
        title.text = data.node_name;
        description.text = data.node_description;
        ability_score.text = data.node_stat.ToString();

        SwapToBackground((int)data.node_type);
    }

    public void SwapToBackground(int num) 
    {
        foreach(GameObject background in backgrounds) 
        {
            background.gameObject.SetActive(false);
        }

        backgrounds[num].SetActive(true);

    }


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
}
