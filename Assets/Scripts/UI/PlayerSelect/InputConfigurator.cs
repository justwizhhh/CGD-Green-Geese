using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class InputConfigurator : MonoBehaviour
{
    // This code would be used during the player select screen, where players can join and leave
    // before gameplay begins

    [Header("Input Settings")]
    public List<string> InvalidDevices = new List<string>();

    [Space(10)]
    [Header("Menu Settings")]
    public List<PlayerSelectSlotUI> UserSlotsUI = new List<PlayerSelectSlotUI>();
    public float UserInputDelay;
    public string NextSceneName;
    public float NextSceneLoadDelay;
    //[HideInInspector] 
    public List<PlayerController> PlayerSkins = new List<PlayerController>();

    [SerializeField] FMODUnity.EventReference PlayerJoinEvent;
    [SerializeField] FMODUnity.EventReference MenuReturnEvent;

    [Space(10)]
    private List<LocalUser> user_inputs = new List<LocalUser>();

    private bool is_input_allowed;
    private PlayerInputManager input_manager;
    private FadeUIAnimator fade_animator;

    private Scene local_scene;
    private IEnumerator currentLoad;

    public static InputConfigurator instance;

    [Space(10)]
    [Header("Music")]
    [SerializeField] FMODUnity.EventReference PSMusicEvent;
    [HideInInspector] public FMOD.Studio.EventInstance PSMusic;
    [Range(0f, 1f)] public float musicVolume = 1.0f;

    private void Awake()
    {
        input_manager = GetComponent<PlayerInputManager>();
        fade_animator = FindFirstObjectByType<FadeUIAnimator>();

        local_scene = SceneManager.GetActiveScene();

        if (instance != null)
        {
            Destroy(instance.gameObject);
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        var menu_resetter = FindFirstObjectByType<MainMenuResetter>();
        if (menu_resetter != null)
            Destroy(menu_resetter);
    }

    private void OnEnable()
    {
        FMODUnity.RuntimeManager.GetBus("Bus:/Music").stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
        FMODUnity.RuntimeManager.GetBus("Bus:/Sounds").stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);

        PSMusic = FMODUnity.RuntimeManager.CreateInstance(PSMusicEvent);
        PSMusic.start();

        input_manager.onPlayerJoined += GetConnectedPlayer;
        input_manager.onPlayerLeft += GetDisconnectedPlayer;

        InputSystem.onDeviceChange += CheckPlayerDevices;

        StartCoroutine(DelayUserInput());
    }

    private void OnDisable()
    {
        input_manager.onPlayerJoined -= GetConnectedPlayer;
        input_manager.onPlayerLeft -= GetDisconnectedPlayer;

        InputSystem.onDeviceChange -= CheckPlayerDevices;
    }

    public void CheckPlayerDevices(InputDevice device, InputDeviceChange change)
    {
        // If a player disconnects their controller, remove them the player select menu
        if (change == InputDeviceChange.Disconnected)
        {
            GetDisconnectedPlayer(user_inputs.Find(x => x.input.devices.Count == 0).input);
        }
    }

    public void GetConnectedPlayer(PlayerInput new_input)
    {
        LocalUser user = new_input.GetComponent<LocalUser>();
        if (!user_inputs.Contains(user))
        {
            // Get rid of the UI input controller from the menu screen if they have one
            if (user.transform.childCount > 0)
            {
                Destroy(user.transform.GetChild(0).gameObject);
            }

            user_inputs.Add(user);


            for (int i = 0; i < UserSlotsUI.Count; i++)
            {
                if (UserSlotsUI[i].AssignedUser == null)
                {
                    UserSlotsUI[i].AssignedUser = user;
                    break;
                }
            }

            if (!PlayerJoinEvent.IsNull)
            {
                FMODUnity.RuntimeManager.PlayOneShot(PlayerJoinEvent);
            }
        }

        UpdateUISlots();
    }

    public void GetDisconnectedPlayer(PlayerInput new_input)
    {
        LocalUser user = new_input.GetComponent<LocalUser>();
        if (user_inputs.Contains(user))
        {
            user_inputs.Remove(new_input.GetComponent<LocalUser>());
            for (int i = 0; i < UserSlotsUI.Count; i++)
            {
                if (UserSlotsUI[i].AssignedUser == user)
                {
                    UserSlotsUI[i].AssignedUser = null;
                    break;
                }
            }

            Destroy(new_input.gameObject);

            if (!MenuReturnEvent.IsNull)
            {
                FMODUnity.RuntimeManager.PlayOneShot(MenuReturnEvent);
            }
        }

        UpdateUISlots();
    }

    private IEnumerator DelayUserInput()
    {
        is_input_allowed = false;
        yield return new WaitForSeconds(UserInputDelay);
        is_input_allowed = true;
    }

    private void UpdateUISlots()
    {
        // Update all player slots on the screen to reflect the currently-active devices/users
        foreach (var ui in UserSlotsUI)
        {
            ui.UpdateSlotInfo();
        }
    }

    private void Update()
    {
        // If all players are ready, load the next scene
        if (is_input_allowed)
        {
            if (user_inputs.Count > 1)
            {
                int ready_num = 0;
                foreach (var user in UserSlotsUI)
                {
                    if (user.IsReady)
                        ready_num++;
                }

                if (ready_num >= 2)
                {
                    is_input_allowed = false;
                    foreach (var user in UserSlotsUI)
                    {
                        user.DisableInput();
                    }

                    StartCoroutine(DelayStartGame());
                }
            }
        }
    }

    private IEnumerator DelayStartGame()
    {
        yield return new WaitForSeconds(NextSceneLoadDelay);

        fade_animator.PlayFadeOutAnimation(StartGameCoroutine);
    }

    private void StartGameCoroutine()
    {
        PSMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);

        Debug.Log("Start game!");
        currentLoad = StartGame();
        StartCoroutine(currentLoad);
    }

    public IEnumerator StartGame()
    {
        input_manager.enabled = false;
        LoadSceneParameters loadParams = new LoadSceneParameters
        {
            loadSceneMode = LoadSceneMode.Additive
        };
        yield return SceneManager.LoadSceneAsync(NextSceneName, loadParams);

        Scene new_scene = SceneManager.GetSceneByName(NextSceneName);

        for (int i = 0; i < user_inputs.Count; i++)
        {
            var user = user_inputs[i];
            SceneManager.MoveGameObjectToScene(user.gameObject, new_scene);

            // Store references to the player skins the users have picked, so the GameplayController can find them later
            var user_slot = UserSlotsUI[i];
            PlayerSkins.Add(user_slot.RobotBodyTypes[user_slot.robot_body_index].GameplayPlayerPrefab);
        }

        yield return SceneManager.UnloadSceneAsync(local_scene);
    }
}
