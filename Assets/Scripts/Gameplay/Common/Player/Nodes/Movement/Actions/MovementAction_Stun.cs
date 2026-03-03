using System.Collections;
using UnityEngine;

public class MovementAction_Stun : BaseMovementAction
{
    // ------------------------------------
    //
    // Player Movement Action - performs a stun move that permanently disables the opponent's input for a short period of time
    //
    // ------------------------------------

    public BasePlayerState AppliedState;
    public float StunStateTime;

    [Space(10)]
    public bool IsLungeStationary;
    public bool IsInputDisabled;
    public float StunLungeForce;
    public float StunLungeImpulseForce;
    public float StunLungeDuration;

    [Space(10)]
    public float StunKnockbackForce;

    [SerializeField]
    private bool is_attack_active;

    private Collider stun_collider;
    private Renderer mesh;
    private Animation anim;

    public override void SetUp()
    {
        base.SetUp();

        StopAllCoroutines();
        stun_collider = GetComponent<Collider>();
        mesh = GetComponentInChildren<Renderer>();
        anim = GetComponent<Animation>();

        is_attack_active = false;
        is_on_cooldown = false;

        stun_collider.enabled = false;
        mesh.enabled = false;
    }

    public void PerformAttack()
    {
        if (!is_on_cooldown && !is_attack_active)
        {
            if (IsInputDisabled)
            {
                player.IsMovementActive = false;
            }
            is_attack_active = true;
            stun_collider.enabled = true;
            mesh.enabled = true;
            anim.Play();

            player.rb.AddForce(player.transform.forward * StunLungeImpulseForce, ForceMode.Impulse);

            StopAllCoroutines();
            StartCoroutine(StunTimer());
        }
    }

    public void EndAttack()
    {
        if (player != null)
        {
            is_attack_active = false;
            player.IsMovementActive = true;

            stun_collider.enabled = false;
            mesh.enabled = false;

            StartCoroutine(CooldownTimer());
        }
    }

    private void FixedUpdate()
    {
        if (is_attack_active)
        {
            if (IsLungeStationary)
            {
                if (player.user.GameplayInput_Movement == Vector2.zero)
                {
                    player.rb.AddForce(player.transform.forward * StunLungeForce, ForceMode.Force);
                }
            }
            else
            {
                player.rb.AddForce(player.transform.forward * StunLungeForce, ForceMode.Force);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (is_attack_active)
        {
            PlayerController other_player;
            other.gameObject.TryGetComponent(out other_player);
            if (other_player != null)
            {
                other_player.rb.AddForce(
                    (other_player.rb.position - player.rb.position).normalized * StunKnockbackForce,
                    ForceMode.Impulse);
                other_player.AssignPlayerState(AppliedState, StunStateTime, 0);
            }
        }
    }

    private IEnumerator StunTimer()
    {
        is_attack_active = true;
        yield return new WaitForSeconds(StunLungeDuration);
        EndAttack();
    }

    private void OnDisable()
    {
#if !UNITY_EDITOR
        EndAttack();
        is_on_cooldown = false;

#endif
    }
}
