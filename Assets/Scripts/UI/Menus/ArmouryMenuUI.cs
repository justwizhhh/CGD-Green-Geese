using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ArmouryMenuUI : BaseMenuUI
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public BasePlayerNode currentNode;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void MenuNavigate(int user_id, Vector2 direction)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                current_selection = Mathf.Clamp(
                current_selection + (int)Mathf.Sign(direction.y * -1),
                0, MenuButtons.Count - 1);

                MenuButtons[current_selection].Select();
            }
        }
    }

    public override void MenuConfirm(int user_id)
    {
        if ((!IsUsedByAllUsers && user_id == 0) || IsUsedByAllUsers)
        {
            if (is_input_allowed)
            {
                MenuButtons[current_selection].onClick.Invoke();
            }
        }
    }

    public void SpawnItem(BasePlayerNode node)
    {
        if (currentNode != null)
        {
            Destroy(currentNode.gameObject);
        }
        currentNode = Instantiate(node, new Vector3(50, 1, 80), Quaternion.Euler(45, 0, 0));
        currentNode.AddComponent<MenuSpinningDiorama>();
        currentNode.GetComponent<MenuSpinningDiorama>().SpinSpeed = 10;
        currentNode.transform.localScale *= 15;
        currentNode.GetComponent<Rigidbody>().useGravity = false;
    }
}
