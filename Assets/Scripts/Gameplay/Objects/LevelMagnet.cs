using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelMagnet : MonoBehaviour
{
    // -----------------------------
    //
    // A generic magnet object that picks up and drops players inside level arenas
    //
    // -----------------------------

    public bool IsPulling;
    public Transform PullOrigin;

    [Space(10)]
    [Header("Physics Settings")]
    public float MinPullForce;
    public float PullForce;
    public float MaxPlayerDistance;
    public float PullTime;
    public float PullDelayTime;

    private float pull_timer;
    private Vector3 player_rotation_cache;
    private RigidbodyConstraints player_constraints_cache;

    // Object/component references
    private Rigidbody rb;
    private List<PlayerController> target_players = new List<PlayerController>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        target_players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).ToList();
        player_constraints_cache = target_players[0].rb.constraints;
        StartCoroutine(MagnetTurnOnDelay());
    }

    // Enable magnetic pull on the player
    [ContextMenu("Enable Pull")]
    public void EnablePull()
    {
        if (target_players.Count != 0)
        {
            foreach (var player in target_players)
            {
                player.IsActive = false;
                player.rb.constraints = RigidbodyConstraints.None;
                player_rotation_cache = player.transform.eulerAngles;
            }

            pull_timer = PullTime;
            IsPulling = true;

            StartCoroutine(MagnetTurnOffDelay());
        }
    }

    // Disable magnetic pull and re-enable input/physics on the player
    public void DisablePull()
    {
        if (target_players.Count != 0)
        {
            foreach (var player in target_players)
            {
                player.transform.SetParent(player.user.transform, true);
                player.transform.eulerAngles = player_rotation_cache;
                player.rb.constraints = player_constraints_cache;
                player.IsActive = true;
            }

            IsPulling = false;
        }
    }

    private void FixedUpdate()
    {
        if (IsPulling)
        {
            PullPlayer();
        }
    }

    // Actual physics of pulling the player towards the magnet
    private void PullPlayer()
    {
        if (target_players.Count != 0)
        {
            foreach (var player in target_players)
            {
                float distance = Vector3.Distance(player.rb.position, PullOrigin.position);

                Vector3 player_dir = (PullOrigin.position - player.rb.position).normalized;
                player_dir = new Vector3(player_dir.x, player_dir.y / 2, player_dir.z);
                float force = Mathf.Lerp(PullTime, (MinPullForce / PullForce), pull_timer) * PullForce;

                player.rb.AddForce(player_dir * force, ForceMode.Force);

                pull_timer -= Time.fixedDeltaTime;
            }
        }     
    }

    public IEnumerator MagnetTurnOnDelay()
    {
        yield return new WaitForSeconds(PullDelayTime);
        EnablePull();

        StopCoroutine(MagnetTurnOnDelay());
        StartCoroutine(MagnetTurnOffDelay());
    }

    public IEnumerator MagnetTurnOffDelay()
    {
        yield return new WaitForSeconds(PullTime);
        DisablePull();

        StopCoroutine(MagnetTurnOffDelay());
        StartCoroutine(MagnetTurnOnDelay());
    }
}
