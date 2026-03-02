using System.Collections;
using System.Collections.Generic;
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

    [Space(10)]
    public PlayerSkinMatcher[] RobotBodyTypes;
    public float InputDelay;

    [HideInInspector] public int robot_body_index;
    private GameObject player_preview;
    private bool input_active = true;

    private void Start()
    {
        UpdatePlayerPreview();
    }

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
            player_preview = RobotBodyTypes[Random.Range(0, RobotBodyTypes.Length - 1)].gameObject;
            player_preview.transform.eulerAngles = new Vector3(0, Random.Range(0, 360), 0);
        }
        else
        {
            DisconnectedUI.SetActive(true);
            ConnectedUI.SetActive(false);
        }
    }

    private void UpdatePlayerPreview()
    {
        for (int i = 0; i < RobotBodyTypes.Length; i++)
        {
            if (i != robot_body_index)
            {
                RobotBodyTypes[i].gameObject.SetActive(false);
            }
            else
            {
                RobotBodyTypes[i].gameObject.SetActive(true);
                player_preview = RobotBodyTypes[i].gameObject;
            }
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

                UpdatePlayerPreview();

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
