using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public float ConnectionInputDelay;
    public string TitlescreenScene;

    [SerializeField] FMODUnity.EventReference MenuMoveEvent;

    [HideInInspector] public int robot_body_index;
    private bool player_slot_active;
    private bool input_active = true;

    private Image panel_image;
    private InputConfigurator input_config;
    private FadeUIAnimator fade_animator;

    private void Awake()
    {
        panel_image = GetComponent<Image>();
        input_config = FindFirstObjectByType<InputConfigurator>();
        fade_animator = FindFirstObjectByType<FadeUIAnimator>();
    }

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
            ConnectedMainText.color = panel_image.color;

            Invoke("EnableConnectionInput", ConnectionInputDelay);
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
            }
        }

        if (!MenuMoveEvent.IsNull)
        {
            FMODUnity.RuntimeManager.PlayOneShot(MenuMoveEvent);
        }
    }

    private void Update()
    {
        if (AssignedUser != null && player_slot_active)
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

            // Exit the player select screen and go back to the titlescreen
            if (input_active && AssignedUser.MenuInput_Cancel)
            {
                fade_animator.PlayFadeOutAnimation(LoadTitlescreen);
            }
        }
    }

    private void ReEnableInput()
    {
        input_active = true;
    }

    private void EnableConnectionInput()
    {
        player_slot_active = true;
    }
    
    private void LoadTitlescreen()
    {
        input_config.PSMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        Destroy(input_config.gameObject);
        SceneManager.LoadScene(TitlescreenScene);
    }
}
