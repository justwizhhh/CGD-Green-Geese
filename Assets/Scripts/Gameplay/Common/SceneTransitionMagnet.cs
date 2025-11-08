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

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void AssignPlayer(PlayerController player)
    {
        target_player = player;
        player_constraints_cache = target_player.rb.constraints;
    }

    // Enable magnetic pull on the player
    [ContextMenu("Enable Pull")]
    public void EnablePull()
    {
        target_player.IsActive = false;
        target_player.rb.constraints = RigidbodyConstraints.None;
        player_rotation_cache = target_player.transform.eulerAngles;

        pull_timer = PullTime;
        IsPulling = true;

        StartCoroutine(PullSequenceTimer());
    }

    // Disable magnetic pull and re-enable input/physics on the player
    public void DisablePull()
    {
        target_player.transform.SetParent(target_player.user.transform, true);
        target_player.transform.eulerAngles = player_rotation_cache;
        target_player.rb.isKinematic = false;
        target_player.rb.constraints = player_constraints_cache;
        target_player.IsActive = true;

        IsPulling = false;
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

    // Actual physics of pulling the player towards the magnet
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

    public void PlayIntroAnim()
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

        target_player.rb.position = PullOrigin.position;
        target_player.transform.SetParent(PullOrigin, true);
        target_player.rb.isKinematic = true;

        moving_out = true;
        yield return new WaitForSeconds(Anim_OutroTime);
        moving_out = false;
        StopCoroutine(PlayOutroAnim());
    }

    // Give the magnet some time to get the player before moving off-screen
    public IEnumerator PullSequenceTimer()
    {
        yield return new WaitForSeconds(PullSequenceTime);
        StartCoroutine(PlayOutroAnim());
        StopCoroutine(PullSequenceTimer());
    }
}
