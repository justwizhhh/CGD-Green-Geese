using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class ArmouryMenuUI : BaseMenuUI
{
    public BasePlayerNode currentNode;

    [Space]
    public ScrollRect ScrollArea;
    public RectTransform ScrollButtonContainer;
    public TMP_Text NodeDescriptionText;
    public RectTransform DescriptionArea;
    [Space]
    public string MainMenuScene;
    [SerializeField]
    private bool isViewing;

    public override void OnEnable()
    {
        
        base.OnEnable();
        SelectButton(0);
        UpdateNodeDescription(MenuButtons[0].GetComponent<NodeDescription>());
        isViewing = false;
        /*foreach (var user in base.user_inputs)
        {
            user.OnViewerEvent.AddListener(Viewing);
        }*/
        
    }

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        if (!isViewing)
        {
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed)
                {
                    if (direction.y != 0)
                    {
                        current_selection = Mathf.Clamp(
                    current_selection + (int)Mathf.Sign(direction.y * -1) + (int)(direction.y * -2),
                    0, MenuButtons.Count - 1);
                    }
                    SelectButton(current_selection);
                    if (direction.x != 0)
                    {
                        current_selection = Mathf.Clamp(
                        current_selection + (int)Mathf.Sign(direction.x),
                        0, MenuButtons.Count - 1);
                    }
                    SelectButton(current_selection);
                }
            }
        }
        else
        {
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed)
                {
                    currentNode.transform.Rotate(direction.y * 10, direction.x * 10, 0, Space.World);
                }
            }
        }
        
    }

    /*
    public override void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                MenuButtons[current_selection].onClick.Invoke();
                UpdateNodeDescription(MenuButtons[current_selection].GetComponent<NodeDescription>());
            }
        }
    }*/

    public override void MenuCancel(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                if (isViewing)
                {
                    isViewing = false;
                    SpawnItem(currentNode);
                }
                else
                {
                    LoadMainMenuScreen();
                }
                
            }
        }
    }

    public void LoadMainMenuScreen()
    {
        PlayFadeAnim(LoadMainMenuScreenAnim);
    }

    private void LoadMainMenuScreenAnim()
    {
        SceneManager.LoadScene(MainMenuScene);
    }

    private void SelectButton(int i)
    {
        // Might be better if node descriptions appeared when you hover over the button instead of pressing/clicking on them?
        Button selected_button = MenuButtons[current_selection];
        selected_button.Select();
        MenuButtons[current_selection].onClick.Invoke();

        UpdateScrollView(selected_button.GetComponent<RectTransform>());
        UpdateNodeDescription(selected_button.GetComponent<NodeDescription>());
    }

    public void SpawnItem(BasePlayerNode node)
    {
        if (currentNode != null)
        {
            Destroy(currentNode.gameObject);
        }
        currentNode = Instantiate(node, new Vector3(2.5f, 1.5f, -5), Quaternion.Euler(45, 0, 0));
        currentNode.AddComponent<MenuSpinningDiorama>();
        currentNode.GetComponent<MenuSpinningDiorama>().SpinSpeed = 10;
        //currentNode.transform.localScale *= 15;
        currentNode.GetComponent<Rigidbody>().useGravity = false;
        isViewing = false;
    }

    public void UpdateScrollView(RectTransform target)
    {
        // Move the scroll rect so that it contains and shows the currently-selected button
        Canvas.ForceUpdateCanvases();

        Vector2 new_pos = 
            (Vector2)ScrollArea.transform.InverseTransformPoint(ScrollButtonContainer.position)
            - (Vector2)ScrollArea.transform.InverseTransformPoint(target.position);
        ScrollButtonContainer.anchoredPosition = new Vector2(ScrollButtonContainer.anchoredPosition.x, new_pos.y);
    }

    public void UpdateNodeDescription(NodeDescription new_desc)
    {
        NodeDescriptionText.SetText(new_desc.description);
    }

    public override void MenuNorth(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
               if (!isViewing)
                {
                    Debug.Log("R pressed");
                    isViewing = true;
                    Destroy(currentNode.GetComponent<MenuSpinningDiorama>());
                }
            }
        }
    }
}
