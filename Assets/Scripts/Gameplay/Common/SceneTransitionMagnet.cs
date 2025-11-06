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
    [Header("Physics Settings")]
    public float MinPullForce;
    public float PullForce;
    public float PullTime;
    public float PullSequenceTime;

    [Space(10)]
    [Header("Animation Settings")]
    public float Anim_SpawnDistance;
    public float Anim_SpawnHeight;
    public float Anim_MoveSpeed;
    public float Anim_OutroTime;

    // Private variables
    private bool moving_in;
    private bool moving_out;
    private Vector3 target_position;

    private float pull_timer;
    private Vector3 player_rotation_cache;
    private RigidbodyConstraints player_constraints_cache;

    // Object/component references
    private Rigidbody rb;
    private PlayerController target_player;
    private GameplayController gameplay_controller;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        gameplay_controller = FindFirstObjectByType<GameplayController>();
    }

    public void AssignPlayer(PlayerController player)
    {
        target_player = player;
        player_constraints_cache = target_player.rb.constraints;
    }

    [ContextMenu("Enable Pull")]
    private void EnablePull()
    {
        target_player.IsActive = false;
        target_player.rb.constraints = RigidbodyConstraints.None;
        player_rotation_cache = target_player.transform.eulerAngles;

        pull_timer = PullTime;
        IsPulling = true;

        StartCoroutine(PullSequenceTimer());
    }

    private void DisablePull(bool let_go)
    {
        target_player.rb.constraints = player_constraints_cache;

        if (let_go)
        {
            target_player.transform.SetParent(null, true);
            target_player.transform.eulerAngles = player_rotation_cache;
            target_player.rb.isKinematic = false;
            target_player.IsActive = true;
        }

        IsPulling = false;
        StartCoroutine(PlayOutroAnim());
    }

    private void FixedUpdate()
    {
        if (IsPulling)
        {
            PullPlayer();
        }

        if (moving_in)
        {
            rb.position = Vector3.MoveTowards(
                rb.position,
                target_position,
                Anim_MoveSpeed * Time.deltaTime);
            if (rb.position == target_position)
            {
                moving_in = false;
                EnablePull();
            }
        }

        if (moving_out)
        {
            rb.position = Vector3.MoveTowards(
                rb.position,
                target_position,
                Anim_MoveSpeed * Time.deltaTime);
        }
    }

    private void PullPlayer()
    {
        var player_rb = target_player.rb;
        float distance = Vector3.Distance(player_rb.position, PullOrigin.position);

        Vector3 player_dir = (PullOrigin.position - player_rb.position).normalized;
        player_dir = new Vector3(player_dir.x, player_dir.y / 4, player_dir.z);
        float force = Mathf.Lerp(PullTime, 0, pull_timer) * PullForce;

        player_rb.AddForce(player_dir * force, ForceMode.Force);

        pull_timer -= Time.fixedDeltaTime;
    }

    // ---------------------------
    //
    // Animation triggers
    //
    // ---------------------------

    public void StartIntroAnim()
    {
        transform.position = new Vector3(
            target_player.transform.position.x,
            target_player.transform.position.y + Anim_SpawnHeight,
            target_player.transform.position.z + Anim_SpawnDistance);
        target_position = new Vector3(
            target_player.transform.position.x,
            target_player.transform.position.y + Anim_SpawnHeight,
            target_player.transform.position.z);

        moving_in = true;
    }

    public IEnumerator PlayOutroAnim()
    {
        target_position = new Vector3(
            target_player.transform.position.x + 50,
            target_position.y,
            target_player.transform.position.z);

        moving_out = true;
        yield return new WaitForSeconds(Anim_OutroTime);

        Debug.Log("Load destroy arena!");
        moving_out = false;
        StopCoroutine(PlayOutroAnim());
    }

    public IEnumerator PullSequenceTimer()
    {
        yield return new WaitForSeconds(PullSequenceTime);

        // Snap players to the magnet, and stop applying forces to them
        target_player.transform.SetParent(PullOrigin, true);
        target_player.rb.isKinematic = true;
        DisablePull(false);

        StopCoroutine(PullSequenceTimer());
    }
}
