using System.Collections;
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
    public MeshRenderer PullEffectRenderer;

    [Space(10)]
    [Header("Physics Settings")]
    public float PullSpeed;
    public Vector3 PullPlayerSpinSpeed;
    public float PullTime;
    public float PullSequenceTime;

    [Space(10)]
    [Header("Animation Settings")]
    public float Anim_SpawnDistance;
    public float Anim_SpawnMinHeight;
    public float Anim_SpawnMaxHeight;
    public float Anim_MoveSpeed;
    public float Anim_OutroTime;
    public FMODUnity.EventReference F_MagnetEvent;

    [Space(10)]
    public float EffectTransparency = 0;

    // Private variables
    private bool moving_in;
    private bool moving_out;
    private Vector3 target_position;
    private Vector3 target_offset;

    FMOD.Studio.EventInstance magnetSound;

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
    }

    // Enable magnetic pull on the player
    [ContextMenu("Enable Pull")]
    public void EnablePull()
    {
        if (target_player == null)
        {
            // Find any player to pull towards them for debugging purposes
            target_player = FindFirstObjectByType<PlayerController>();
        }

        target_player.IsActive = false;
        target_player.rb.useGravity = false;
        target_player.rb.isKinematic = true;
        target_player.rb.constraints = RigidbodyConstraints.None;
        target_player.main_col.enabled = false;

        IsPulling = true;

        if (!F_MagnetEvent.IsNull)
        {
            magnetSound = FMODUnity.RuntimeManager.CreateInstance(F_MagnetEvent);
            magnetSound.start();
        }

        GetComponent<Animation>().Play();
        StartCoroutine(PullSequenceTimer());
    }

    // Disable magnetic pull and re-enable input/physics on the player
    [ContextMenu("Disable Pull")]
    public void DisablePull()
    {
        target_player.transform.SetParent(target_player.user.transform, true);
        target_player.IsActive = true;
        target_player.rb.useGravity = true;
        target_player.rb.isKinematic = false;
        target_player.rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        target_player.transform.eulerAngles = new Vector3(0, target_player.transform.eulerAngles.y, 0);
        target_player.main_col.enabled = true;

        IsPulling = false;
    }

    private void Update()
    {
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

            target_player.rb.position = rb.position + target_offset;
        }

        // Update the pulling effect material to be semi-transparent
        if (PullEffectRenderer != null)
        {
            PullEffectRenderer.material.SetFloat("_Transparency", EffectTransparency);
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
        var player_rb = target_player.rb;
        float distance = Vector3.Distance(player_rb.position, PullOrigin.position);

        Vector3 player_dir = (PullOrigin.position - player_rb.position).normalized;
        player_dir = new Vector3(player_dir.x, player_dir.y / 4, player_dir.z);

        player_rb.transform.position = Vector3.MoveTowards(player_rb.position, PullOrigin.position, PullSpeed * Time.fixedDeltaTime);
        player_rb.transform.eulerAngles += PullPlayerSpinSpeed * Time.fixedDeltaTime;
    }

    // ---------------------------
    //
    // Animation triggers
    //
    // ---------------------------

    public void PlayIntroAnim()
    {
        float random_y = Random.Range(Anim_SpawnMinHeight, Anim_SpawnMaxHeight);
        
        transform.position = new Vector3(
            target_player.transform.position.x,
            random_y,
            target_player.transform.position.z + Anim_SpawnDistance);
        target_position = new Vector3(
            target_player.transform.position.x,
            random_y,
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
        target_player.rb.isKinematic = true;

        target_offset = target_player.rb.position - rb.position;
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

    private void OnDisable()
    {
        magnetSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }
}
