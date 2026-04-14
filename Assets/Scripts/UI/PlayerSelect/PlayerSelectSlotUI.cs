using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerSelectSlotUI : MonoBehaviour
{
    [HideInInspector] public bool IsReady = false;
    public LocalUser AssignedUser;

    [Space(10)]
    public GameObject DisconnectedUI;
    public GameObject ConnectedUI;

    [Space(10)]
    public TMP_Text DisconnectedMainText;
    public TMP_Text ConnectedMainText;
    public GameObject ChangeSkinAnimation;
    public GameObject ReadyText;
    public Slider ReadySlider;

    [Space(10)]
    public PlayerSkinMatcher[] RobotBodyTypes;
    public float InputDelay;
    public float ConnectionInputDelay;
    public float ReadyUpInputTime;
    public string TitlescreenScene;

    [SerializeField] FMODUnity.EventReference MenuMoveEvent;
    [SerializeField] FMODUnity.EventReference MenuSubmitEvent;
    [SerializeField] FMODUnity.EventReference MenuReturnEvent;

    [HideInInspector] public int robot_body_index;
    private bool player_slot_active;
    private bool input_active = true;

    private float ready_input_timer;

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
        robot_body_index = Random.Range(0, RobotBodyTypes.Length);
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
            var _controller = AssignedUser.input.GetDevice<Gamepad>();
            if (_controller is XInputController)
            {
                Debug.Log("XBOX controller detected.");
                AssignedUser.controllerType = LocalUser.ControllerType.XBox;
            }
            else if (_controller is DualShockGamepad)
            {
                Debug.Log("PS controller detected.");
                AssignedUser.controllerType = LocalUser.ControllerType.Playstation;
            }
            else if (_controller is SwitchProControllerHID)
            {
                Debug.Log("SWITCH controller detected.");
                AssignedUser.controllerType = LocalUser.ControllerType.Switch;
            }
            else
            {
                Debug.Log("Unknown controller type detected.");
                Debug.Log(_controller);
                AssignedUser.controllerType = LocalUser.ControllerType.Default;
            }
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

            // Mark yourself as ready by holding down the Start button
            if (!IsReady)
            {
                if (AssignedUser.MenuInput_Submit)
                {
                    ready_input_timer += Time.deltaTime;
                    if (ready_input_timer > ReadyUpInputTime)
                    {
                        IsReady = true;
                        ready_input_timer = 0;

                        FMODUnity.RuntimeManager.PlayOneShot(MenuSubmitEvent);
                        ReadyText.SetActive(true);
                        ChangeSkinAnimation.SetActive(false);

                        StopAllCoroutines();
                        enabled = false;
                    }
                }
                else
                {
                    if (ready_input_timer > 0)
                        ready_input_timer -= Time.deltaTime;
                    else
                    {
                        ready_input_timer = 0;
                    }
                }

                ReadySlider.value = Mathf.InverseLerp(0, ReadyUpInputTime, ready_input_timer);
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
        FMODUnity.RuntimeManager.PlayOneShot(MenuReturnEvent);
        input_config.PSMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        Destroy(input_config.gameObject);
        SceneManager.LoadScene(TitlescreenScene);
    }
}
