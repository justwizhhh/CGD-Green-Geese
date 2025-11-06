using System.Collections;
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
    public Transform PlayerSpawnPoint;

    [Space(5)]
    [Header("Prefab Settings")]
    public GameObject PlayerPrefab;

    [Space(20)]
    [Header("SEARCH PHASE")]
    public float Search_MaxTime;
    public CinemachineCamera Search_GameplayCamera;
    public CinemachineTargetGroup Search_GameplayCameraTargets;
    public CinemachineCamera Search_OutroCamera;
    public SceneTransitionMagnet Search_OutroMagnetPrefab;

    [Space(5)]
    [Header("DESTROY PHASE")]
    public float Destroy_MaxTime;

    // Events
    [HideInInspector] public UnityEvent players_loaded = new UnityEvent();

    // Private variables
    private float current_game_time;
    private bool is_phase_transitioning;
    private List<SceneTransitionMagnet> outro_magnets = new List<SceneTransitionMagnet>();

    private List<LocalUser> users = new List<LocalUser>();
    private List<PlayerController> players = new List<PlayerController>();

    private void Awake()
    {
        users = FindObjectsByType<LocalUser>(FindObjectsSortMode.None).ToList();

        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SwitchGameState(GameplayStates.Search);
        CreatePlayers();
        CreateOutroMagnets();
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

            Search_GameplayCameraTargets.AddMember(new_player.transform, 1, 1);

            players_loaded.Invoke();
        }
    }

    private void CreateOutroMagnets()
    {
        foreach (PlayerController player in players)
        {
            var magnet = Instantiate(Search_OutroMagnetPrefab);
            outro_magnets.Add(magnet);
            magnet.AssignPlayer(player);
            magnet.gameObject.SetActive(false);
        }
    }

    private void UpdateGameState()
    {
        if (!is_phase_transitioning)
        {
            switch (CurrentGameplayState)
            {
                case GameplayStates.Search:
                    current_game_time -= Time.deltaTime;
                    if (current_game_time <= 0)
                    {
                        is_phase_transitioning = true;
                        DisableAllPlayers();
                        StartCoroutine(Search_OutroTransition());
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
    }

    public void EnableAllPlayers()
    {
        foreach (PlayerController player in players)
        {
            player.IsActive = true;
        }
    }

    public void DisableAllPlayers()
    {
        foreach (PlayerController player in players)
        {
            player.IsActive = false;
        }
    }

    public void SwitchGameState(GameplayStates new_state)
    {
        switch (new_state)
        {
            case GameplayStates.Search:
                current_game_time = Search_MaxTime;
                Search_GameplayCamera.gameObject.SetActive(true);
                Search_OutroCamera.gameObject.SetActive(false);
                
                break;

            case GameplayStates.Destroy:
                current_game_time = Destroy_MaxTime;
                // Load new scene and move players to the new battle scene
                break;

            default:
            case GameplayStates.Inactive:
                current_game_time = -1;
                // Disable all players and physics objects while showing UI animation(s)
                break;
        }

        CurrentGameplayState = new_state;
        is_phase_transitioning = false;
    }

    // ---------------------------
    //
    // Phase transitions
    //
    // ---------------------------

    private IEnumerator Search_OutroTransition()
    {
        Search_GameplayCamera.gameObject.SetActive(false);
        Search_OutroCamera.gameObject.SetActive(true);
        foreach (SceneTransitionMagnet magnet in outro_magnets)
        {
            magnet.gameObject.SetActive(true);
            magnet.StartIntroAnim();
        }
        
        yield return new WaitForSeconds(5);

        EnableAllPlayers();
        SwitchGameState(GameplayStates.Destroy);

        StopCoroutine(Search_OutroTransition());
    }
}
