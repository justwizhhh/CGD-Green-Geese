using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using UnityEngine.SceneManagement;
using FMOD.Studio;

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
        None,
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
            return SceneManager.GetSceneByName(ResultsScreenScene); // This is probably bad!
        }
    }

    public PlayerController[] GetPlayers()
    { 
            return players.ToArray();  
    }

    public bool IsGamePaused;

    [Header("Level Settings")]
    public GameplayStates CurrentGameplayState;
    public int TotalPlayers;
    public int MaxPlayerPoints;
    public string SearchPhaseScene;
    public string DestroyPhaseScene;
    public string ResultsScreenScene;
    public string TitlescreenScene;

    [Space(5)]
    [Header("Prefab Settings")]
    public GameObject UserPrefab;
    public PlayerController PlayerPrefab;
    public List<Material> PlayerMaterials = new List<Material>();
    public Color Player1RingColour;
    public Color Player2RingColour;
    public Color DefaultPlayerRingColour;

    [Space(20)]
    [Header("Search Phase Settings")]
    public float Search_MaxTime;
    public SearchPhaseUI Search_UI;
    public FMODUnity.EventReference SearchPhaseEndSound;

    [Space(5)]
    [Header("Destroy Phase Settings")]
    public float Destroy_MaxTime;
    public DestroyPhaseUI Destroy_UI;

    [Space(5)]
    [Header("Misc.")]
    public ResultsScreenUI Results_UI;
    public GameObject Pause_UI;
    public string F_MusicBusName;
    public FMODUnity.EventReference F_PauseSoundEvent;
    public FMODUnity.EventReference F_UnpauseSoundEvent;
    public FMODUnity.EventReference F_DestroyPhaseBeginEvent;

    // Events
    [HideInInspector] public UnityEvent<List<PlayerController>, List<CinemachineCamera>> m_SearchPhaseStarted 
        = new UnityEvent<List<PlayerController>, List<CinemachineCamera>>();
    [HideInInspector] public UnityEvent m_SearchPhaseEnded
        = new UnityEvent();
    [HideInInspector] public UnityEvent m_DestroyPhaseStarted
        = new UnityEvent();
    [HideInInspector] public UnityEvent m_DestroyPhaseSuddenDeath
        = new UnityEvent();
    [HideInInspector] public UnityEvent<int> m_DestroyPhaseEnded 
        = new UnityEvent<int>();

    [HideInInspector] public UnityEvent<List<int>> m_RoundStarted
        = new UnityEvent<List<int>>();
    [HideInInspector] public UnityEvent<int, List<int>> m_RoundCompleted
        = new UnityEvent<int, List<int>>();
    [HideInInspector] public UnityEvent m_ResultsScreenLoaded
        = new UnityEvent();

    private UnityAction TransitionComplete;

    [HideInInspector] public UnityEvent<int> m_UpdateRoundUI;
    [HideInInspector] public UnityEvent<float> m_UpdateTimeUI;

    // Private variables
    private bool is_initialised = false;
    private float time_scale_cache = 1;
    private int current_game_round;
    private float current_game_time;

    private List<int> current_player_score = new List<int>();
    private int winning_player_id;

    private bool is_phase_transitioning;
    private bool sudden_death_called;

    private Bus musicBus;

    // Object references
    private SearchLevelInfo search_level_info;
    private DestroyLevelInfo destroy_level_info;

    private List<LocalUser> users = new List<LocalUser>();
    private List<PlayerController> players = new List<PlayerController>();
    private List<PlayerController> player_skin_caches = new List<PlayerController>();
    private GameplaySettings settings;

    private GameplayMusicManager music_manager;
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

        musicBus = FMODUnity.RuntimeManager.GetBus(F_MusicBusName);

        music_manager = GetComponent<GameplayMusicManager>();
        anim = GetComponentInChildren<Animator>();
        settings = FindFirstObjectByType<GameplaySettings>();
    }

    private void Start()
    {
        if (!is_initialised)
        {
            StartGame();
        }
    }

    private void CheckGameplaySettings()
    {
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
        else
        {
            PlayerKnockbackOn();
        }
    }

    private void Update()
    {
        UpdateGameState();
    }

    // Assign every 'LocalUser' in the scene with a player character to take control of
    private void CreatePlayers()
    {
        players.Clear();
        InputConfigurator input_config = FindFirstObjectByType<InputConfigurator>(FindObjectsInactive.Include);

        for (int i = 0; i < users.Count; i++)
        {
            var user = users[i];
            user.SwitchActionMap("Gameplay");

            // Store a cache of each player's skin prefab so they can be reloaded from the Results screen if needed
            PlayerController player_prefab = null;
            if (player_skin_caches.Count >= users.Count)
            {
                player_prefab = player_skin_caches[i];
            }
            else
            {
                if (input_config == null)
                {
                    player_prefab = PlayerPrefab;
                }
                else
                {
                    player_prefab = input_config.PlayerSkins[i];
                    player_skin_caches.Add(input_config.PlayerSkins[i]);
                }
            }
            
            // Make sure players don't overlap and push each others' nodes around when first spawned
            Vector3 spawn_pos = new Vector3(i * 10, 25, 0);
            PlayerController new_player = 
                Instantiate(player_prefab, spawn_pos, Quaternion.identity, user.transform)
                    .GetComponent<PlayerController>();
            new_player.AssignMaterial(PlayerMaterials[i]);
            new_player.AssignCollisionLayer(i == 0 ? "Player1" : "Player2");

            // Assign player number
            if (i <= 2)
            {
                new_player._owner = (Owner)(i + 1); // 0 is None 1 Player1 2 Player2 3 CPU

                switch (new_player._owner)
                {
                    case Owner.Player1:
                        new_player.AssignRingColour(Player1RingColour);
                        new_player.AssignUIColour(Player1RingColour);
                        break;

                    case Owner.Player2:
                        new_player.AssignRingColour(Player2RingColour);
                        new_player.AssignUIColour(Player2RingColour);
                        break;

                    default:
                        new_player.AssignRingColour(DefaultPlayerRingColour);
                        new_player.AssignUIColour(Color.white);
                        break;
                }
            }

            new_player.AssignMaterial(PlayerMaterials[i]);

            players.Add(new_player);
            current_player_score.Add(0);
        }

        if (input_config != null)
        {
            input_config.gameObject.SetActive(false);
        }
        else
        {
            player_skin_caches.Clear();
        }
    }

    // Update every player's score, and keep track of the one that just got defeated
    private void UpdatePlayerTallies(int losing_player_id)
    {
        if (losing_player_id != -1)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (i != losing_player_id)
                {
                    winning_player_id = i;
                    current_player_score[i]++;
                    break;
                }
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

                        m_UpdateTimeUI.Invoke(current_game_time);
                    }

                    break;

                case GameplayStates.Destroy:
                    if (destroy_level_info != null)
                    {
                        current_game_time -= Time.deltaTime;
                        if (current_game_time <= 0)
                        {
                            if (!sudden_death_called)
                            {
                                sudden_death_called = true;
                                m_DestroyPhaseSuddenDeath.Invoke();
                            }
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

                        m_UpdateTimeUI.Invoke(current_game_time);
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

    public void StartGame()
    {
        Search_UI.gameObject.SetActive(true);
        CreatePlayers();
        ResetGame();
        Search_IntroTransition();
        is_initialised = true;

        CheckGameplaySettings();
    }

    public void ResetGame()
    {
        // Reset time, score, and round counters if game has been restarted from the results screen
        current_game_time = 0;
        current_game_round = 0;
        for (int i = 0; i < users.Count; i++)
        {
            current_player_score[i] = 0;
        }

        m_RoundStarted.Invoke(current_player_score);
        m_UpdateRoundUI.Invoke(current_game_round);
    }

    // Start of the Search phase
    public void Search_IntroTransition()
    {
        if (CurrentGameplayState == GameplayStates.Search)
            return;
        Debug.Log("Search phase STARTED");

        StartCoroutine(LoadSearchScene());
    }

    private IEnumerator LoadSearchScene() 
    {
        if (SceneManager.GetSceneByName(DestroyPhaseScene).isLoaded)
        {
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(DestroyPhaseScene);

            if (!unloadOp.isDone)
                yield return null;
        }

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(SearchPhaseScene, LoadSceneMode.Additive);
        loadOp.completed += Search_OnSceneLoad;

    }

    // Setting up the scene at the start of the Search phase
    private void Search_OnSceneLoad(AsyncOperation operation)
    {
        CurrentGameplayState = GameplayStates.Search;

        SceneManager.SetActiveScene(GetActiveScene);
        DynamicGI.UpdateEnvironment();

        search_level_info = FindFirstObjectByType<SearchLevelInfo>();

        // Object updates
        EnableAllPlayers();
        PlayerInvincibilityOn();
        PlayerResultsScreenStateOff();
        search_level_info.InitialiseIntro(players);

        // Data/variable updates
        UpdatePause(false, true);
        current_game_round++;
        current_game_time = Search_MaxTime;
        is_phase_transitioning = false;
        search_level_info.EnableCameras();
        search_level_info.EnableSpawner();

        m_SearchPhaseStarted.Invoke(players, search_level_info.cameras);

        // UI updates
        Destroy_UI.gameObject.SetActive(false);
        Search_UI.gameObject.SetActive(true);
        m_UpdateTimeUI.Invoke(current_game_time);
        m_UpdateRoundUI.Invoke(current_game_round);
        Search_UI.EnablePlayerIcons();
        Search_UI.GetNewCameras(search_level_info.brains);
        // TO-DO: make these player icons persistent across games
        // E.g. if the players choose to play again, that's when the previously winning player could get a crown
        Search_UI.UpdatePlayerIconText(-1);
        /*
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
        */
        m_RoundStarted.Invoke(current_player_score);

        anim.SetTrigger("SearchIntro");
    }

    // End of the Search phase
    private void Search_OutroTransition()
    {
        Debug.Log("Search phase ENDED");

        is_phase_transitioning = true;
        DisableAllPlayers();
        UpdatePause(false, true);
        search_level_info.InitialiseOutro();
        search_level_info.DisableSpawner();

        m_SearchPhaseEnded.Invoke();

        Search_UI.DisablePlayerIcons();

        if (!SearchPhaseEndSound.IsNull)
        {
            FMODUnity.RuntimeManager.PlayOneShot(SearchPhaseEndSound);
        }

        TransitionComplete = Destroy_IntroTransition;
        anim.SetTrigger("SearchOutro");
    }

    // Start of the Destroy phase
    public void Destroy_IntroTransition()
    {
        if (CurrentGameplayState == GameplayStates.Destroy)
            return;
        Debug.Log("Destroy phase STARTED");


        StartCoroutine(LoadDestroyScene());
    }

    private IEnumerator LoadDestroyScene()
    {
        if (SceneManager.GetSceneByName(SearchPhaseScene).isLoaded)
        {
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(SearchPhaseScene);
            if (!unloadOp.isDone)
                yield return null;
        }

        AsyncOperation loadOP = SceneManager.LoadSceneAsync(DestroyPhaseScene, LoadSceneMode.Additive);
        loadOP.completed += Destroy_OnSceneLoad;
    }

    // Setting up the scene for the start of the Destroy phase
    private void Destroy_OnSceneLoad(AsyncOperation operation)
    {
        CurrentGameplayState = GameplayStates.Destroy;

        SceneManager.SetActiveScene(GetActiveScene);

        destroy_level_info = FindFirstObjectByType<DestroyLevelInfo>();

        // Data/variable updates
        UpdatePause(false, true);
        current_game_time = Destroy_MaxTime;
        DisableAllPlayers();
        PlayerInvincibilityOff();
        destroy_level_info.InitialiseIntro(players);
        sudden_death_called = false;

        // UI updates
        Search_UI.gameObject.SetActive(false);
        Destroy_UI.gameObject.SetActive(true);
        m_UpdateTimeUI.Invoke(current_game_time);
        m_UpdateRoundUI.Invoke(current_game_round);
        Destroy_UI.EnablePlayerIcons();
        Destroy_UI.GetNewCameras(destroy_level_info.GameplayCameraBrains);
        Destroy_UI.UpdatePlayerScoreUI(current_player_score);

        TransitionComplete = Destroy_ReEnablePlayers;

        m_DestroyPhaseStarted.Invoke();

        anim.SetTrigger("DestroyIntro");

        DynamicGI.UpdateEnvironment();
    }

    private void Destroy_ReEnablePlayers()
    {
        FMODUnity.RuntimeManager.PlayOneShot(F_DestroyPhaseBeginEvent);
        EnableAllPlayers();
    }

    // End of the Destroy phase
    private void Destroy_OutroTransition()
    {
        Debug.Log("Destroy phase ENDED");

        is_phase_transitioning = true;
        DisableAllPlayers();
        UpdatePause(false, true);
        Destroy_UI.DisablePlayerIcons();
        destroy_level_info.InitialiseOutro();

        m_RoundCompleted.Invoke(winning_player_id + 1, current_player_score);
        if (current_player_score.Contains(MaxPlayerPoints))
        {
            m_DestroyPhaseEnded.Invoke(winning_player_id + 1);

            TransitionComplete = Results_IntroTransition;
            anim.SetTrigger("GameOver");
        }
        else
        {
            TransitionComplete = Search_IntroTransition;
            anim.SetTrigger("DestroyOutro");
        }
    }

    // Start of the Results screen
    public void Results_IntroTransition()
    {
        Debug.Log("Results screen has been loaded");
        if (CurrentGameplayState == GameplayStates.Inactive)
            return;

        StartCoroutine(LoadResultsScene());
    }

    private IEnumerator LoadResultsScene() 
    {
        AsyncOperation unloadOP;
        if (SceneManager.GetSceneByName(SearchPhaseScene).isLoaded) 
        {
            unloadOP = SceneManager.UnloadSceneAsync(SearchPhaseScene);
        }
        else
        {
            unloadOP = SceneManager.UnloadSceneAsync(DestroyPhaseScene);
        }

        if (!unloadOP.isDone)
            yield return null;

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(ResultsScreenScene, LoadSceneMode.Additive);
        loadOp.completed += Results_OnSceneLoad;
    }

    // Setting up the scene at the start of the Search phase
    private void Results_OnSceneLoad(AsyncOperation operation)
    {
        CurrentGameplayState = GameplayStates.Inactive;

        SceneManager.SetActiveScene(GetActiveScene);

        // Data/variable updates
        UpdatePause(false, true);
        is_phase_transitioning = false;

        // Object updates
        EnableAllPlayers();
        PlayerInvincibilityOn();
        PlayerResultsScreenStateOn();
        foreach (var player in players)
        {
            player.nodeManager.DisableCornerUI();
            player.nodeManager.DisableNodeUI();

            // Only let the player spin around and not move on the result screen
            player.IsPlayerAbleToMove = false;
        }

        ResultsScreenManager results = FindFirstObjectByType<ResultsScreenManager>();
        results.Initialise(players, winning_player_id);

        // UI updates
        Destroy_UI.DisablePlayerIcons();
        Destroy_UI.gameObject.SetActive(false);
        Results_UI.gameObject.SetActive(true);
        Results_UI.InitialiseUI(winning_player_id + 1);

        m_ResultsScreenLoaded.Invoke();

        anim.SetTrigger("Results");
    }

    private void TitlescreenSceneUnload()
    {
        AsyncOperation unloadOp;
        if (SceneManager.GetSceneByName(SearchPhaseScene).isLoaded)
        {
            unloadOp = SceneManager.UnloadSceneAsync(SearchPhaseScene);
        }
        else
        {
            unloadOp = SceneManager.UnloadSceneAsync(DestroyPhaseScene);
        }

        unloadOp.completed += TitlescreenSceneLoad;
    }

    private void TitlescreenSceneLoad(AsyncOperation operation)
    {
        SceneManager.LoadScene(TitlescreenScene);
    }

    // ---------------------------
    //
    // Public game event functions
    //
    // ---------------------------

    public void UpdatePause(bool quit_game, bool force_unpause = false)
    {
        if (CurrentGameplayState == GameplayStates.Search || CurrentGameplayState == GameplayStates.Destroy)
        {
            if (!force_unpause)
            {
                IsGamePaused = !IsGamePaused;

                if (IsGamePaused)
                {
                    float music_volume;
                    musicBus.getVolume(out music_volume);
                    if (music_volume > 0.1f)
                    {
                        musicBus.setVolume(music_volume / 3);
                    }
                    FMODUnity.RuntimeManager.PlayOneShot(F_PauseSoundEvent);

                    time_scale_cache = Time.timeScale;
                    Time.timeScale = 0;

                    Pause_UI.SetActive(true);
                }
                else
                {
                    if (quit_game)
                    {
                        // WIP - put players back into player select and then let them back into the titlescreen from there
                        Time.timeScale = 1;
                        TitlescreenSceneUnload();
                    }
                    else
                    {
                        float music_volume;
                        musicBus.getVolume(out music_volume);
                        musicBus.setVolume(music_volume * 3);
                        FMODUnity.RuntimeManager.PlayOneShot(F_UnpauseSoundEvent);

                        Time.timeScale = time_scale_cache;
                        Pause_UI.SetActive(false);
                    }
                }
            }
            else
            {
                time_scale_cache = 1;
                Time.timeScale = 1;
                Pause_UI.SetActive(false);
            }
        }
        else
        {
            time_scale_cache = 1;
            Time.timeScale = 1;
            Pause_UI.SetActive(false);
        }

        Pause_UI.transform.SetAsLastSibling();
    }

    public void EnableAllPlayers()
    {
        is_phase_transitioning = false;
        foreach (PlayerController player in players)
        {
            try
            {
                player.IsActive = true;
                player.IsMovementActive = true;
                player.IsPlayerInvincible = false;
                player.IsPlayerBeingPushed = false;
                player.IsPlayerAbleToMove = true;
                player.rb.linearDamping = 1;
                player.rb.linearVelocity = Vector3.zero;
                player.transform.localScale = Vector3.one;
                player.EnableCollision(true);
                player._nodeManager.RefreshNodes();
                player._nodeManager.EnableCornerUI();
                player.health.enabled = true;
                player.health.ResetHealth();
                player.health.ForceRemoveHitFlash();
                player.RemoveAllPlayerStates();
                player.HighlightRingMesh.enabled = true;
            }
            catch (System.Exception ex)
            {
                Debug.LogError(ex.ToString());
            }
        }
    }

    public void DisableAllPlayers(bool refresh_nodes = true)
    {
        is_phase_transitioning = true;
        foreach (PlayerController player in players)
        {
            player.IsActive = false;
            player.IsMovementActive = false;

            if (refresh_nodes)
                player._nodeManager.RefreshNodes();

            player.rb.linearVelocity = new Vector3(0, player.rb.linearVelocity.y, 0);
            player._nodeManager.DisableCornerUI();
            player._nodeManager.DisableNodeUI();
            player.health.ForceRemoveHitFlash();
            player.RemoveAllPlayerStates();
            player.HighlightRingMesh.enabled = false;
        }
    }

    public void DeleteAllPlayers()
    {
        Search_UI.DeletePlayerIcons();
        foreach (PlayerController player in players)
        {
            Destroy(player.gameObject);
        }
    }

    public void PlayerInvincibilityOn()
    {
        foreach (PlayerController player in players)
        {
            player.health.CanReceiveDamage = false;
        }

        players[0].ToggleCollisionWithOtherPlayer("Player2", true);
        players[1].ToggleCollisionWithOtherPlayer("Player1", true);
    }

    public void PlayerInvincibilityOff()
    {
        foreach (PlayerController player in players)
        {
            player.health.CanReceiveDamage = true;
        }

        players[0].ToggleCollisionWithOtherPlayer("Player2", false);
        players[1].ToggleCollisionWithOtherPlayer("Player1", false);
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

    public void PlayerResultsScreenStateOn()
    {
        foreach (PlayerController player in players)
        {
            player.movementAbility = false;
        }
    }

    public void PlayerResultsScreenStateOff()
    {
        foreach (PlayerController player in players)
        {
            player.movementAbility = true;
        }
    }

    public void EnableResultsUIComp()
    {
        GetComponentInChildren<ResultsScreenUI>().enabled = true;
    }

    public void DisableResultsUIComp()
    {
        GetComponentInChildren<ResultsScreenUI>().enabled = false;
    }

    // ---------------------------
    //
    // Debug Keys functions
    //
    // ---------------------------

    public void ForceCompleteRound()
    {
        m_RoundCompleted.Invoke(winning_player_id + 1, current_player_score);
    }

    public void ForceCompleteGame()
    {
        DisableAllPlayers();
        if (Search_UI != null)
        {
            Search_UI.gameObject.SetActive(false);
            Search_UI.DisablePlayerIcons();
        }
        if (Destroy_UI != null)
        {
            Destroy_UI.gameObject.SetActive(false);
            Destroy_UI.DisablePlayerIcons();
        }

        m_DestroyPhaseEnded.Invoke(winning_player_id + 1);
    }
}
