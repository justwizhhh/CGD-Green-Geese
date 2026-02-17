using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerSelectSlotUI : MonoBehaviour
{
    public LocalUser AssignedUser;

    [Space(10)]
    public GameObject DisconnectedUI;
    public GameObject ConnectedUI;

    [Space(10)]
    public TMP_Text DisconnectedMainText;
    public TMP_Text ConnectedMainText;
    public GameObject ConnectedPlayerPreview;

    [Space(10)]
    public GameObject[] RobotBodyTypes;
    public float InputDelay;

    private int robot_body_index;
    private bool input_active = true;

    public void UpdateSlotInfo()
    {
        StartCoroutine(UpdateSlotInfoDelay());
    }

    private IEnumerator UpdateSlotInfoDelay()
    {
        yield return new WaitForEndOfFrame();
        if (AssignedUser != null)
        {
            DisconnectedUI.SetActive(false);
            ConnectedUI.SetActive(true);

            ConnectedMainText.SetText("Player " + (AssignedUser.input.user.index + 1) + " has connected!");
            ConnectedPlayerPreview.transform.eulerAngles = new Vector3(0, Random.Range(0, 360), 0);
        }
        else
        {
            DisconnectedUI.SetActive(true);
            ConnectedUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (AssignedUser != null)
        {
            float input = AssignedUser.MenuInput_Movement.x;
            if (input_active && input != 0)
            {
                robot_body_index += (int)Mathf.Sign(input);

                if (robot_body_index >= RobotBodyTypes.Length)
                    robot_body_index = 0;
                if (robot_body_index < 0)
                    robot_body_index = RobotBodyTypes.Length - 1;

                input_active = false;
                Invoke("ReEnableInput", InputDelay);
            }
        }
    }

    private void ReEnableInput()
    {
        input_active = true;
    }
}
