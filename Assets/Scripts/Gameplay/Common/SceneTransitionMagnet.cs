using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SceneTransitionMagnet : MonoBehaviour
{
    // -----------------------------
    //
    // The magnet object prop that will pick up and move players around during scene transitions
    //
    // -----------------------------

    public bool IsPulling;
    public Transform PullOrigin;

    [Space(10)]
    public float MinPullForce;
    public float PullForce;
    public float PullTime;
    public float PullSequenceTime;

    private float pull_timer;

    private List<PlayerController> players = new List<PlayerController>();
    private List<Vector3> player_rotation_cache = new List<Vector3>();
    private RigidbodyConstraints player_constraints_cache;

    private GameplayController gameplay_controller;

    private void Awake()
    {
        gameplay_controller = FindFirstObjectByType<GameplayController>();
    }

    private void OnEnable()
    {
        gameplay_controller.players_loaded.AddListener(FindPlayers);
    }

    private void OnDisable()
    {
        gameplay_controller.players_loaded.RemoveAllListeners();
    }

    private void FindPlayers()
    {
        players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).ToList();
        player_constraints_cache = players[0].rb.constraints;
    }

    [ContextMenu("Enable Pull")]
    private void EnablePull()
    {
        player_rotation_cache.Clear();

        foreach (PlayerController player in players)
        {
            player.IsActive = false;
            
            player.rb.constraints = RigidbodyConstraints.None;
            player_rotation_cache.Add(player.transform.eulerAngles);
        }
        pull_timer = PullTime;
        IsPulling = true;

        StartCoroutine(PullSequenceTimer());
    }

    [ContextMenu("Disable Pull")]
    private void DisablePullDebug()
    {
        DisablePull(true);
    }

    private void DisablePull(bool let_go)
    {
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];

            player.rb.constraints = player_constraints_cache;

            if (let_go)
            {
                player.transform.SetParent(null, true);
                player.transform.eulerAngles = player_rotation_cache[i];
                player.rb.isKinematic = false;
                player.IsActive = true;
            }
        }
        IsPulling = false;
    }

    private void FixedUpdate()
    {
        if (IsPulling)
        {
            PullPlayers();
        }
    }

    private void PullPlayers()
    {
        foreach (PlayerController player in players)
        {
            var rb = player.rb;
            float distance = Vector3.Distance(rb.position, PullOrigin.position);

            Vector3 player_dir = (PullOrigin.position - rb.position).normalized;
            player_dir = new Vector3(player_dir.x, player_dir.y / 4, player_dir.z);

            float force = Mathf.Lerp(PullTime, 0, pull_timer) * PullForce;

            rb.AddForce(player_dir * force, ForceMode.Force);
        }

        pull_timer -= Time.fixedDeltaTime;
    }

    private IEnumerator PullSequenceTimer()
    {
        yield return new WaitForSeconds(PullSequenceTime);

        // Snap players to the magnet, and stop applying forces to them
        foreach (PlayerController player in players)
        {
            player.transform.SetParent(PullOrigin, true);
            player.rb.isKinematic = true;
            DisablePull(false);
        }

        StopCoroutine(PullSequenceTimer());
    }
}
