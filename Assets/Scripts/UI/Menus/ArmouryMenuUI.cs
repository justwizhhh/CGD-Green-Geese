using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ArmouryMenuUI : BaseMenuUI
{
    public BasePlayerNode currentNode;

    [Space]
    public int MenuRows;
    public int MenuColumns;
    public float WeaponMoveSpeed;
    public float WeaponRotationSpeed;
    public float MenuMoveSpeed;
    public float DescriptionMoveSpeed;

    [Space]
    public ScrollRect ScrollArea;
    public RectTransform ScrollButtonContainer;
    public Vector3 NodeSpawnOffset;
    public TMP_Text NodeDescriptionText;
    public RectTransform DescriptionArea;

    [Space]
    public string MainMenuScene;
    
    private bool isViewing;
    private bool isNodeMoving;
    private bool isSliderMoving;
    private bool isDescriptionMoving;

    [Space]
    public RectTransform ScrollRect1;
    public RectTransform ScrollRect2;
    public RectTransform DescRect1;
    public RectTransform DescRect2;

    public GameObject viewPrompt;

    public FMODUnity.EventReference F_ZoomInEvent;
    public FMODUnity.EventReference F_ZoomOutEvent;


    public override void OnEnable()
    {
        base.OnEnable();
        SelectButton(0);
        UpdateNodeDescription(MenuButtons[0].GetComponent<NodeDescription>());
        isViewing = false;
    }

    private void Update()
    {
        if (isViewing)
        {
            if (isNodeMoving)
            {
                currentNode.transform.position = Vector3.MoveTowards(currentNode.transform.position, new Vector3(0,1,-7.5f), WeaponMoveSpeed * Time.deltaTime);
                if (Vector3.Distance(currentNode.transform.position, new Vector3(0, 0, -7.5f)) < 0.001f)
                {
                    currentNode.transform.position = new Vector3(0, 0, -7.5f);
                    isNodeMoving = false;
                }
            }
            if (isSliderMoving)
            {
                ScrollArea.transform.localPosition = Vector3.MoveTowards(ScrollArea.transform.localPosition, ScrollRect1.localPosition , MenuMoveSpeed * Time.deltaTime);
                if (Vector3.Distance(currentNode.transform.localPosition, ScrollRect1.localPosition) < 0.001f)
                {
                    ScrollArea.transform.localPosition = ScrollRect1.localPosition;
                    isSliderMoving = false;
                }
            }
            if (isDescriptionMoving)
            {
                DescriptionArea.transform.localPosition = Vector3.MoveTowards(DescriptionArea.transform.localPosition, DescRect1.localPosition, DescriptionMoveSpeed * Time.deltaTime);
                if (Vector3.Distance(currentNode.transform.localPosition, DescRect1.localPosition) < 0.001f)
                {
                    ScrollArea.transform.localPosition = DescRect1.localPosition;
                    isDescriptionMoving = false;
                }
            }
        }
        else if (!isViewing)
        {
            if (isNodeMoving)
            {
                currentNode.transform.position = Vector3.MoveTowards(currentNode.transform.position, NodeSpawnOffset, WeaponMoveSpeed * Time.deltaTime);
                if (Vector3.Distance(currentNode.transform.position, NodeSpawnOffset) < 0.001f)
                {
                    currentNode.transform.position = NodeSpawnOffset;
                    isNodeMoving = false;
                }
            }
            if (isSliderMoving)
            {
                ScrollArea.transform.localPosition = Vector3.MoveTowards(ScrollArea.transform.localPosition, ScrollRect2.localPosition, MenuMoveSpeed * Time.deltaTime);
                if (Vector3.Distance(currentNode.transform.localPosition, ScrollRect2.localPosition) < 0.001f)
                {
                    ScrollArea.transform.localPosition = ScrollRect2.localPosition;
                    isSliderMoving = false;
                }
            }
            if (isDescriptionMoving)
            {
                DescriptionArea.transform.localPosition = Vector3.MoveTowards(DescriptionArea.transform.localPosition, DescRect2.localPosition, DescriptionMoveSpeed * Time.deltaTime);
                if (Vector3.Distance(currentNode.transform.localPosition, DescRect2.localPosition) < 0.001f)
                {
                    ScrollArea.transform.localPosition = DescRect2.localPosition;
                    isDescriptionMoving = false;
                }
            }
        }
    }

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        if (!isViewing)
        {
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed && !fade_animator.is_fading)
                {
                    base.MenuNavigate(user_id, direction);

                    int current_row = current_selection / MenuColumns;
                    int current_column = current_selection % MenuColumns;

                    if (direction.x != 0)
                    {
                        current_column += (int)Mathf.Sign(direction.x);
                    }
                    if (direction.y != 0)
                    {
                        current_row += (int)Mathf.Sign(direction.y * -1);
                    }

                    current_row = Mathf.Clamp(current_row, 0, MenuRows - 1);
                    current_column = Mathf.Clamp(current_column, 0, MenuColumns - 1);
                    current_selection = current_row * MenuColumns + current_column;
                    if (current_selection >= MenuButtons.Count)
                    {
                        current_selection = MenuButtons.Count - 1;
                    }

                    SelectButton(current_selection);
                }
            }
        }
    }

    //Possible extra: press A to play the node's attack or movement animation
    public override void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                if (!isViewing)
                {
                    isViewing = true;
                    isNodeMoving = true;
                    isSliderMoving = true;
                    isDescriptionMoving = true;
                    Destroy(currentNode.GetComponent<MenuSpinningDiorama>());
                    viewPrompt.SetActive(false);

                    FMODUnity.RuntimeManager.PlayOneShot(F_ZoomInEvent);
                }

                if (currentNode.GetType() == typeof(BasePlayerAttackNode)) 
                {
                    //Play Attack Animations
                }
                else if (currentNode.GetType() == typeof(BasePlayerMovementNode))
                {
                    //Play Movement Animations
                }
            }
        }
    }

    public override void MenuCancel(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed && !fade_animator.is_fading)
            {
                if (isViewing)
                {
                    isViewing = false;
                    isDescriptionMoving = true;
                    isNodeMoving = true;
                    isSliderMoving = true;
                    currentNode.AddComponent<MenuSpinningDiorama>();
                    currentNode.GetComponent<MenuSpinningDiorama>().SpinSpeed = 10;
                    viewPrompt.SetActive(true);

                    FMODUnity.RuntimeManager.PlayOneShot(F_ZoomOutEvent);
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
        FMODUnity.RuntimeManager.PlayOneShot(MenuReturnEvent);
        PlayFadeAnim(LoadMainMenuScreenAnim);
    }

    private void LoadMainMenuScreenAnim()
    {
        SceneManager.LoadScene(MainMenuScene);
    }

    private void SelectButton(int i)
    {
        Button selected_button = MenuButtons[current_selection];
        selected_button.Select();
        MenuButtons[current_selection].onClick.Invoke();

        UpdateScrollView(selected_button.GetComponent<RectTransform>());
        UpdateNodeDescription(selected_button.GetComponent<NodeDescription>());

        StartCoroutine(InputDelayTimer());
    }

    public void SpawnItem(BasePlayerNode node)
    {
        if (currentNode != null)
        {
            Destroy(currentNode.gameObject);
        }
        currentNode = Instantiate(node, NodeSpawnOffset, Quaternion.Euler(45, 0, 0));
        currentNode.AddComponent<MenuSpinningDiorama>();
        currentNode.GetComponent<MenuSpinningDiorama>().SpinSpeed = 10;
        currentNode.GetComponent<MenuSpinningDiorama>().SetRandomRotation();
        //currentNode.transform.localScale *= 15;
        currentNode.GetComponent<Rigidbody>().useGravity = false;
        currentNode.GetComponent<BasePlayerNode>().enabled = false;

        Animator anim = currentNode.GetComponent<Animator>();
        if (anim != null)
        {
            anim.enabled = false;
        }
        else
        {
            Animator child_anim = currentNode.GetComponentInChildren<Animator>();
            if (child_anim != null)
            {
                child_anim.enabled = false;
            }
        }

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

    public override void MenuRotate(int user_id, Vector2 rotation)
    {
        if (isViewing)
        {
            if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
            {
                if (is_input_allowed)
                {
                    currentNode.transform.Rotate(
                        rotation.y * WeaponRotationSpeed * Time.deltaTime, 
                        rotation.x * WeaponRotationSpeed * Time.deltaTime, 0, Space.World);
                }
            }
        }
    }
}
