using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
    public string SearchPhaseScene;
    public string DestroyPhaseScene;

    [Space(5)]
    [Header("Prefab Settings")]
    public GameObject PlayerPrefab;
    public SceneTransitionMagnet Search_OutroMagnetPrefab;

    [Space(20)]
    [Header("Search Phase Settings")]
    public float Search_MaxTime;

    [Space(5)]
    [Header("Destroy Phase Settings")]
    public float Destroy_MaxTime;

    // Events
    [HideInInspector] public UnityEvent players_loaded = new UnityEvent();
    private UnityAction transition_complete;

    // Private variables
    private bool is_initialised = false;
    private float current_game_time;
    private bool is_phase_transitioning;

    private SearchLevelInfo search_level_info;
    private DestroyLevelInfo destroy_level_info;

    // Object/component references
    private List<SceneTransitionMagnet> outro_magnets = new List<SceneTransitionMagnet>();

    private List<LocalUser> users = new List<LocalUser>();
    private List<PlayerController> players = new List<PlayerController>();

    private Animator anim;

    private void Awake()
    {
        if (users.Count == 0)
        {
            users = FindObjectsByType<LocalUser>(FindObjectsSortMode.None).ToList();
        }
        anim = GetComponentInChildren<Animator>();
        
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (!is_initialised)
        {
            Search_IntroTransition();
            CreatePlayers();
            is_initialised = true;
        }
    }

    private void Update()
    {
        UpdateGameState();
    }

    private void CreatePlayers()
    {
        // Assign every user a player character to take control of
        for (int i = 0; i < users.Count; i++)
        {
            var user = users[i];
            user.SwitchActionMap("Gameplay");

            PlayerController new_player = Instantiate(PlayerPrefab, user.transform).GetComponent<PlayerController>();
            players.Add(new_player);

            players_loaded.Invoke();
        }
    }

    private void CreateOutroMagnets()
    {
        outro_magnets.Clear();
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
                    if (search_level_info != null)
                    {
                        current_game_time -= Time.deltaTime;
                        if (current_game_time <= 0)
                        {
                            Search_OutroTransition();
                        }
                    }

                    break;

                case GameplayStates.Destroy:
                    if (destroy_level_info != null)
                    {
                        current_game_time -= Time.deltaTime;
                        if (current_game_time <= 0)
                        {
                            Destroy_OutroTransition();
                        }
                    }

                    break;

                case GameplayStates.Inactive:
                    // Nothing
                    break;
            }
        }
    }

    // ---------------------------
    //
    // Phase transitions
    //
    // ---------------------------

    public void TriggerTransitionDelegate()
    {
        if (transition_complete != null)
        {
            transition_complete.DynamicInvoke();
            transition_complete = null;
        }
    }

    private void Search_IntroTransition()
    {
        Debug.Log("Search phase STARTED");

        SceneManager.LoadScene(SearchPhaseScene);
        SceneManager.sceneLoaded += Search_OnSceneLoad;
    }

    private void Search_OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        search_level_info = FindFirstObjectByType<SearchLevelInfo>();

        current_game_time = Search_MaxTime;
        is_phase_transitioning = false;
        search_level_info.GameplayCamera.gameObject.SetActive(true);
        search_level_info.OutroCamera.gameObject.SetActive(false);

        EnableAllPlayers();
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];
            player.transform.position = search_level_info.PlayerSpawnPoints[i].position;
            player.transform.rotation = search_level_info.PlayerSpawnPoints[i].rotation;
            search_level_info.GameplayCameraTargets.AddMember(player.transform, 1, 1);
        }
        CreateOutroMagnets();

        CurrentGameplayState = GameplayStates.Search;
        SceneManager.sceneLoaded -= Search_OnSceneLoad;
    }

    private void Search_OutroTransition()
    {
        Debug.Log("Search phase ENDED");

        is_phase_transitioning = true;
        DisableAllPlayers();

        search_level_info.GameplayCamera.gameObject.SetActive(false);
        search_level_info.OutroCamera.gameObject.SetActive(true);
        foreach (SceneTransitionMagnet magnet in outro_magnets)
        {
            magnet.gameObject.SetActive(true);
            magnet.StartIntroAnim();
        }

        transition_complete = Destroy_IntroTransition;
        anim.SetTrigger("SearchOutro");
    }

    private void Destroy_IntroTransition()
    {
        Debug.Log("Destroy phase STARTED");

        foreach (SceneTransitionMagnet magnet in outro_magnets)
        {
            magnet.DisablePull(true);
        }

        SceneManager.LoadScene(DestroyPhaseScene);
        SceneManager.sceneLoaded += Destroy_OnSceneLoad;
    }

    private void Destroy_OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        destroy_level_info = FindFirstObjectByType<DestroyLevelInfo>();

        current_game_time = Destroy_MaxTime;
        is_phase_transitioning = false;
        EnableAllPlayers();
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];
            player.transform.position = destroy_level_info.PlayerSpawnPoints[i].position;
            player.transform.rotation = destroy_level_info.PlayerSpawnPoints[i].rotation;
            search_level_info.GameplayCameraTargets.AddMember(player.transform, 1, 1);
        }

        PlayFadeIn();

        CurrentGameplayState = GameplayStates.Destroy;
        SceneManager.sceneLoaded -= Destroy_OnSceneLoad;
    }

    private void Destroy_OutroTransition()
    {
        Debug.Log("Destroy phase ENDED");
        Search_IntroTransition();
    }

    // ---------------------------
    //
    // Public game event functions
    //
    // ---------------------------

    public void EnableAllPlayers()
    {
        foreach (PlayerController player in players)
        {
            player.IsActive = true;
            player.rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

    public void DisableAllPlayers()
    {
        foreach (PlayerController player in players)
        {
            player.IsActive = false;
        }
    }

    public void PlayFadeIn()
    {
        anim.SetTrigger("FadeIn");
    }

    public void PlayFadeOut()
    {
        anim.SetTrigger("FadeOut");
    }
}
