using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

public class DebugGameplayController : MonoBehaviour
{
    [Header("Level Settings")]
    public Transform[] PlayerSpawnPoints;

    [Space(10)]
    [Header("Prefab Settings")]
    public bool Invincible;
    public GameObject PlayerPrefab;

    public CinemachineTargetGroup CameraTargets;

    private List<LocalUser> users = new List<LocalUser>();
    private List<PlayerController> players = new List<PlayerController>();
    private CinemachineBrain cam;
    private GameplaySettings settings;

    public static DebugGameplayController instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Duplicate 'DebugGameplayController' objects detected! Deleting duplicate...");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

        users = FindObjectsByType<LocalUser>(FindObjectsSortMode.InstanceID).ToList();
        cam = GetComponentInChildren<CinemachineBrain>();
        settings = GetComponentInChildren<GameplaySettings>();
    }

    private void Start()
    {
        // Assign every user a player character to take control of
        for (int i = 0; i < users.Count; i++)
        {
            if (users[i].input.enabled)
            {
                users[i].transform.SetParent(null);
                users[i].SwitchActionMap("Gameplay");
            }

            PlayerController new_player = Instantiate(PlayerPrefab, users[i].transform).GetComponent<PlayerController>();
            new_player.GetComponent<PlayerHealth>().CanReceiveDamage = true;
            if (Invincible)
                new_player.GetComponent<PlayerHealth>().current_health = 999999;

            if (i <= 2)
            {
                new_player._owner = (Owner)(i + 1);
            }

            if (PlayerSpawnPoints.Length <= i)
            {
                // Use a default center position in the scene if no spawn points have been initialised
                new_player.transform.position = PlayerSpawnPoints[0].position + new Vector3(0, 10, 0);
            }
            else
                new_player.transform.position = PlayerSpawnPoints[i].position;
            players.Add(new_player);

            new_player.AssignCamera(cam);
            CameraTargets.AddMember(new_player.transform, 1, 1);
        }

        // Update test settings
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
