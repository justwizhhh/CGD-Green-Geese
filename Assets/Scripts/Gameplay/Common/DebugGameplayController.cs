using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugGameplayController : MonoBehaviour
{
    [Header("Level Settings")]
    public Transform PlayerSpawnPoint;

    [Space(10)]
    [Header("Prefab Settings")]
    public GameObject PlayerPrefab;

    [Header("Demo Camera Settings")]
    public CinemachineCamera TopDownCamera;
    public CinemachineCamera CombatCamera;
    public CinemachineTargetGroup CameraTargets;

    public bool DEMO_IsInCombatMode;
    
    private List<LocalUser> users = new List<LocalUser>();
    private List<PlayerController> players = new List<PlayerController>();

    private void Awake()
    {
        users = FindObjectsByType<LocalUser>(FindObjectsSortMode.None).ToList();
    }

    private void Start()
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
        }
    }

    private void Update()
    {
        // DEMO - demonstrate both topdown and combat cameras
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
