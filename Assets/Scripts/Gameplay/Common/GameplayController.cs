using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameplayController : MonoBehaviour
{
    // -----------------------------
    //
    // A general game manager object that keeps track of the current game phase
    // and loads different scenes based on player progress
    //
    // -----------------------------

    public enum GameplayStates
    {
        Search,
        Destroy,
        Inactive // This state is enabled during UI transitions, or when the game is over
    }

    [Header("Level Settings")]
    public GameplayStates CurrentGameplayState;
    public float SearchPhaseTime;
    public float DestroyPhaseTime;
    public Transform PlayerSpawnPoint;

    [Space(10)]
    [Header("Prefab Settings")]
    public GameObject PlayerPrefab;

    // Events
    [HideInInspector] public UnityEvent players_loaded = new UnityEvent();

    // Private variables
    private float current_game_time;

    private List<LocalUser> users = new List<LocalUser>();
    private List<PlayerController> players = new List<PlayerController>();

    // ------------------------------------------------
    // DEMO FEATURES - TO BE REMOVED LATER
    [Header("Demo Camera Settings")]
    public CinemachineCamera TopDownCamera;
    public CinemachineCamera CombatCamera;
    public CinemachineTargetGroup CameraTargets;

    public bool DEMO_IsInCombatMode;
    // ------------------------------------------------

    private void Awake()
    {
        users = FindObjectsByType<LocalUser>(FindObjectsSortMode.None).ToList();

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        CreatePlayers();
    }

    private void Update()
    {
        UpdateGameState();
    }

    private void CreatePlayers()
    {
        // Assign every user a player character to take control of
        foreach (LocalUser user in users)
        {
            SceneManager.MoveGameObjectToScene(user.gameObject, SceneManager.GetActiveScene());

            user.SwitchActionMap("Gameplay");

            PlayerController new_player = Instantiate(PlayerPrefab, user.transform).GetComponent<PlayerController>();
            new_player.transform.position = PlayerSpawnPoint.position;
            players.Add(new_player);

            // DEMO - make sure the main cameras follow both players on-screen
            CameraTargets.AddMember(new_player.transform, 1, 1);

            players_loaded.Invoke();
        }
    }

    private void UpdateGameState()
    {
        switch (CurrentGameplayState)
        {
            case GameplayStates.Search:
                current_game_time -= Time.deltaTime;
                if (current_game_time <= 0)
                {
                    SwitchGameState(GameplayStates.Destroy);
                }

                break;

            case GameplayStates.Destroy:
                current_game_time -= Time.deltaTime;
                if (current_game_time <= 0)
                {
                    SwitchGameState(GameplayStates.Search);
                }

                break;

            case GameplayStates.Inactive:
                // Nothing
                break;
        }
    }

    public void SwitchGameState(GameplayStates new_state)
    {
        switch (new_state)
        {
            case GameplayStates.Search:
                current_game_time = SearchPhaseTime;
                // Play transition animation and enable players to move
                break;

            case GameplayStates.Destroy:
                current_game_time = DestroyPhaseTime;
                // Load new scene and move players to the new battle scene
                break;

            default:
            case GameplayStates.Inactive:
                current_game_time = -1;
                // Disable all players and physics objects while showing UI animation(s)
                break;
        }

        CurrentGameplayState = new_state;
    }
    
    private void DemoCameraUpdate()
    {
        // Demonstrate both topdown and combat cameras
        if (players.Count > 1)
        {
            if (DEMO_IsInCombatMode)
            {
                CombatCamera.gameObject.SetActive(true);
                TopDownCamera.gameObject.SetActive(false);

                foreach (PlayerController player in players)
                {
                    player.IsInCombat = true;
                }

                players[0].CombatCameraTarget = players[1].gameObject;
            }
            else
            {
                CombatCamera.gameObject.SetActive(false);
                TopDownCamera.gameObject.SetActive(true);

                foreach (PlayerController player in players)
                {
                    player.IsInCombat = false;
                }

                players[1].CombatCameraTarget = players[0].gameObject;
            }
        }
    }
}
