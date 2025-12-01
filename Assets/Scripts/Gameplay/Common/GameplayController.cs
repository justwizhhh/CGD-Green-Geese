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

    public static GameplayController instance;

    public static Scene GetCurrentScene()
    {
        return instance.GetActiveScene;
    }

    public Scene GetActiveScene
    {
        get
        {
            switch (CurrentGameplayState)
            {
                case GameplayStates.Search:
                    return SceneManager.GetSceneByName(SearchPhaseScene);
                case GameplayStates.Destroy:
                    return SceneManager.GetSceneByName(DestroyPhaseScene);
            }
            return SceneManager.GetSceneByName(MenuScene); // This is probably bad!
        }
    }


    [Header("Level Settings")]
    public GameplayStates CurrentGameplayState;
    public int TotalRounds;
    public int TotalPlayers;
    public string SearchPhaseScene;
    public string DestroyPhaseScene;
    public string MenuScene;

    [Space(5)]
    [Header("Prefab Settings")]
    public GameObject UserPrefab;
    public GameObject PlayerPrefab;
    public List<Material> PlayerMaterials = new List<Material>();
    public SceneTransitionMagnet Search_OutroMagnetPrefab;

    [Space(20)]
    [Header("Search Phase Settings")]
    public List<float> Search_MaxTimes = new List<float>();
    public SearchPhaseUI Search_UI;

    [Space(5)]
    [Header("Destroy Phase Settings")]
    public List<float> Destroy_MaxTimes = new List<float>();
    public DestroyPhaseUI Destroy_UI;

    // Events
    [HideInInspector] public UnityEvent<List<PlayerController>, List<CinemachineCamera>> PlayersLoaded 
        = new UnityEvent<List<PlayerController>, List<CinemachineCamera>>();
    [HideInInspector] public UnityEvent<int> RoundCompleted = new UnityEvent<int>();
    [HideInInspector] public UnityEvent<int> GameCompleted = new UnityEvent<int>();
    private UnityAction TransitionComplete;

    [HideInInspector] public UnityEvent<float> UpdateTimeUI;
    [HideInInspector] public UnityEvent<int> UpdateRoundUI;

    // Private variables
    private bool is_initialised = false;
    private int current_game_round;
    private float current_game_time;

    private List<int> current_player_score = new List<int>();
    private int defeated_player_id;

    private bool is_phase_transitioning;

    private SearchLevelInfo search_level_info;
    private DestroyLevelInfo destroy_level_info;

    // Object/component references
    private List<SceneTransitionMagnet> outro_magnets = new List<SceneTransitionMagnet>();

    private List<LocalUser> users = new List<LocalUser>();
    private List<PlayerController> players = new List<PlayerController>();
    private GameplaySettings settings;

    private Animator anim;

    private void Awake()
    {
        if (instance != null)
        {
            //PANIC THERE SHOULDNT BE 2!!!
            Debug.LogError("OH NO THERE IS 2 GAMEPLAY CONTROLLERS PANIC!!!");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

        if (users.Count == 0)
        {
            users = FindObjectsByType<LocalUser>(FindObjectsSortMode.InstanceID).ToList();
            users.Reverse();

            // Debug - if no users can be found, create new ones
            if (users.Count == 0)
            {
                for (int i = 0; i < TotalPlayers; i++)
                {
                    users.Add(Instantiate(UserPrefab).GetComponent<LocalUser>());
                }
            }
        }
        anim = GetComponentInChildren<Animator>();
        settings = FindFirstObjectByType<GameplaySettings>();
    }

    private void Start()
    {
        if (!is_initialised)
        {
            Search_IntroTransition();
            CreatePlayers();
            current_game_round = 0;
            is_initialised = true;

            // DEMO - toggle player knockback on or off based on the menu settings
            if (settings != null)
            {
                if (settings.CanPlayerTakeKnockback)
                {
                    PlayerKnockbackOn();
                }
                else
                {
                    PlayerKnockbackOff();
                }
            }
        }
    }

    private void Update()
    {
        UpdateGameState();
    }

    // Assign every 'LocalUser' in the scene with a player character to take control of
    private void CreatePlayers()
    {
        for (int i = 0; i < users.Count; i++)
        {
            var user = users[i];
            user.SwitchActionMap("Gameplay");

            PlayerController new_player = Instantiate(PlayerPrefab, user.transform).GetComponent<PlayerController>();
            new_player.AssignMaterial(PlayerMaterials[i]);

            // Assign player number
            if (i <= 2)
            {
                new_player._owner = (Owner)(i + 1); // 0 is None 1 Player1 2 Player2 3 CPU
            }

            players.Add(new_player);
            current_player_score.Add(0);
        }
    }

    private void CreatePlayerIconsUI()
    {
        PlayersLoaded.Invoke(players, search_level_info.cameras);
    }

    // Pool all of the magnet objects that will pick up the players at the end of Search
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

    // Update every player's score, and keep track of the one that just got killed in the round
    private void UpdatePlayerTallies(int player_id)
    {
        defeated_player_id = player_id;

        if (defeated_player_id != -1)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (i == defeated_player_id)
                {
                    continue;
                }
                current_player_score[i]++;
            }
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

                        UpdateTimeUI.Invoke(current_game_time);
                    }

                    break;

                case GameplayStates.Destroy:
                    if (destroy_level_info != null)
                    {
                        current_game_time -= Time.deltaTime;
                        if (current_game_time <= 0)
                        {
                            UpdatePlayerTallies(-1);
                            Destroy_OutroTransition();
                        }

                        for (int i = 0; i < players.Count; i++)
                        {
                            if (players[i].health.enabled == false)
                            {
                                UpdatePlayerTallies(i);
                                Destroy_OutroTransition();
                                break;
                            }
                        }

                        UpdateTimeUI.Invoke(current_game_time);
                    }

                    break;

                case GameplayStates.Inactive:
                    // Nothing - this state will be used to navigate UI at the end of a round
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
        if (TransitionComplete != null)
        {
            TransitionComplete.DynamicInvoke();
            TransitionComplete = null;
        }
    }

    // Start of the Search phase
    public void Search_IntroTransition()
    {
        Debug.Log("Search phase STARTED");

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(SearchPhaseScene, LoadSceneMode.Additive);
        loadOp.completed += Search_OnSceneLoad;


        if (SceneManager.GetSceneByName(DestroyPhaseScene).isLoaded)
        {
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(DestroyPhaseScene);
        }
    }

    // Setting up the scene at the start of the Search phase
    private void Search_OnSceneLoad(AsyncOperation operation)
    {

        CurrentGameplayState = GameplayStates.Search;

        SceneManager.SetActiveScene(GetActiveScene);

        search_level_info = FindFirstObjectByType<SearchLevelInfo>();

        // Data/variable updates
        current_game_time = Search_MaxTimes[current_game_round];
        current_game_round++;
        is_phase_transitioning = false;
        search_level_info.EnableCameras();

        // Object updates
        EnableAllPlayers();
        PlayerInvincibilityOn();
        search_level_info.InitialiseIntro(players);
        CreatePlayerIconsUI();
        CreateOutroMagnets();

        // UI updates
        Destroy_UI.gameObject.SetActive(false);
        Search_UI.gameObject.SetActive(true);
        UpdateTimeUI.Invoke(current_game_time);
        Search_UI.EnablePlayerIcons();
        Search_UI.GetNewCameras(search_level_info.brains);
        UpdateRoundUI.Invoke(current_game_round);
        if (current_game_round > 1)
        {
            if (current_player_score.Distinct().Count() < 2)
            {
                Search_UI.UpdatePlayerIconText(-1);
            }
            else
            {
                Search_UI.UpdatePlayerIconText(current_player_score.IndexOf(current_player_score.Max()));
            }
        }
        anim.SetTrigger("SearchIntro");

    }

    // End of the Search phase
    private void Search_OutroTransition()
    {
        Debug.Log("Search phase ENDED");

        is_phase_transitioning = true;
        DisableAllPlayers();
        search_level_info.InitialiseOutro();

        foreach (SceneTransitionMagnet magnet in outro_magnets)
        {
            magnet.gameObject.SetActive(true);
            magnet.PlayIntroAnim();
        }

        Search_UI.DisablePlayerIcons();

        TransitionComplete = Destroy_IntroTransition;
        anim.SetTrigger("SearchOutro");
    }

    // Start of the Destroy phase
    public void Destroy_IntroTransition()
    {
        Debug.Log("Destroy phase STARTED");

        foreach (SceneTransitionMagnet magnet in outro_magnets)
        {
            magnet.DisablePull();
        }

        AsyncOperation loadOP = SceneManager.LoadSceneAsync(DestroyPhaseScene, LoadSceneMode.Additive);
        loadOP.completed += Destroy_OnSceneLoad;

        if (SceneManager.GetSceneByName(SearchPhaseScene).isLoaded)
        {
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(SearchPhaseScene);
        }
    }

    // Setting up the scene for the start of the Destroy phase
    private void Destroy_OnSceneLoad(AsyncOperation operation)
    {
        // UI updates
        CurrentGameplayState = GameplayStates.Destroy;

        SceneManager.SetActiveScene(GetActiveScene);

        destroy_level_info = FindFirstObjectByType<DestroyLevelInfo>();

        // Data/variable updates
        current_game_time = Destroy_MaxTimes[current_game_round];
        DisableAllPlayers();
        PlayerInvincibilityOff();
        destroy_level_info.InitialiseIntro(players);

        // Object updates
        Search_UI.gameObject.SetActive(false);
        Destroy_UI.gameObject.SetActive(true);
        UpdateTimeUI.Invoke(current_game_time);
        Destroy_UI.EnablePlayerIcons();
        Destroy_UI.GetNewCameras(destroy_level_info.GameplayCameraBrains);
        UpdateRoundUI.Invoke(current_game_round);
        TransitionComplete = EnableAllPlayers;
        anim.SetTrigger("DestroyIntro");

    }

    // End of the Destroy phase
    private void Destroy_OutroTransition()
    {
        is_phase_transitioning = true;
        DisableAllPlayers();
        destroy_level_info.InitialiseOutro();

        //Destroy_UI.DisablePlayerIcons();

        Debug.Log("Destroy phase ENDED");

        // Boot player back to titlescreen if all rounds have been completed
        if (current_game_round >= TotalRounds)
        {
            if (current_player_score.Distinct().Count() < 2)
            {
                GameCompleted.Invoke(-1);
            }
            else
            {
                int winning_player = current_player_score.IndexOf(current_player_score.Max()) + 1;
                GameCompleted.Invoke(winning_player);
            }

            TransitionComplete = EndGameTransition;
            anim.SetTrigger("GameOver");
        }
        else
        {
            if (defeated_player_id == -1)
            {
                RoundCompleted.Invoke(defeated_player_id);
            }
            else
            {
                RoundCompleted.Invoke(defeated_player_id + 1);
            }

            TransitionComplete = Search_IntroTransition;
            anim.SetTrigger("DestroyOutro");
        }
    }

    private void EndGameTransition()
    {
        Debug.Log("End of game reached!");

        foreach (var player in players)
        {
            Destroy(player.gameObject);
        }
        SceneManager.MoveGameObjectToScene(gameObject, SceneManager.GetActiveScene());
        SceneManager.LoadScene(MenuScene);
    }

    // ---------------------------
    //
    // Public game event functions
    //
    // ---------------------------

    public void EnableAllPlayers()
    {
        is_phase_transitioning = false;
        foreach (PlayerController player in players)
        {
            player.IsActive = true;
            player.health.enabled = true;
            player.health.ResetHealth();
        }
    }

    public void DisableAllPlayers()
    {
        is_phase_transitioning = true;
        foreach (PlayerController player in players)
        {
            player.IsActive = false;
        }
    }

    public void PlayerInvincibilityOn()
    {
        foreach (PlayerController player in players)
        {
            player.health.CanReceiveDamage = false;
        }
    }

    public void PlayerInvincibilityOff()
    {
        foreach (PlayerController player in players)
        {
            player.health.CanReceiveDamage = true;
        }
    }

    public void PlayerKnockbackOn()
    {
        foreach (PlayerController player in players)
        {
            player.health.CanReceiveKnockback = true;
        }
    }

    public void PlayerKnockbackOff()
    {
        foreach (PlayerController player in players)
        {
            player.health.CanReceiveKnockback = false;
        }
    }
}
