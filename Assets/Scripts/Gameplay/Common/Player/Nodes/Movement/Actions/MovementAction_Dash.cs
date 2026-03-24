using System.Collections;
using UnityEngine;

public class MovementAction_Dash : BaseMovementAction
{
    // ------------------------------------
    //
    // Player Movement Action - performs a boost dash move for a short period of time
    //
    // ------------------------------------

    public BasePlayerState AppliedState;
    public float StunStateTime;

    [Space(10)]
    public bool IsInputDisabled;
    public float DashForce;
    public float DashImpulseForce;
    public float DashDuration;
    public FMODUnity.EventReference F_DashEvent;

    private bool is_attack_active;
    private Vector2 input_cache;

    private Animation anim;

    public override void SetUp()
    {
        base.SetUp();

        StopAllCoroutines();
        anim = GetComponent<Animation>();

        is_attack_active = false;
        is_on_cooldown = false;
    }

    private Quaternion GetNewRotation(Vector2 input)
    {
        if (input != Vector2.zero)
        {
            Vector3 dir = new Vector3(input.x, 0f, input.y).normalized;
            return Quaternion.LookRotation(dir, Vector3.up);
        }
        else
        {
            return player.rb.rotation;
        }  
    }

    public void PerformAttack()
    {
        if (!is_on_cooldown && !is_attack_active && player.user.GameplayInput_Movement != Vector2.zero)
        {
            if (IsInputDisabled)
            {
                player.IsMovementActive = false;
            }
            anim.Stop();
            anim.Play();

            player.rb.linearVelocity = new Vector3(0, player.rb.linearVelocity.y, 0);
            player.rb.angularVelocity = Vector2.zero;

            input_cache = player.user.GameplayInput_Movement;
            player.transform.rotation = GetNewRotation(input_cache);

            player.rb.AddForce(player.transform.forward * DashImpulseForce, ForceMode.Impulse);

            if (!F_DashEvent.IsNull)
            {
                FMOD.Studio.EventInstance dashSound = FMODUnity.RuntimeManager.CreateInstance(F_DashEvent);
                dashSound.start();
            }

            StopAllCoroutines();
            StartCoroutine(StunTimer());

            is_attack_active = true;
        }
    }

    public void EndAttack()
    {
        if (player != null)
        {
            is_attack_active = false;
            player.IsMovementActive = true;

            // After the dash has ended, cap the player's speed back to what their max velocity would be with their current movement node
            Vector3 new_velocity = player.rb.linearVelocity.normalized * Mathf.Sqrt(movement_node.MaxMoveSpeed);
            player.rb.linearVelocity = new Vector3(new_velocity.x, player.rb.linearVelocity.y, new_velocity.z);

            StartCoroutine(CooldownTimer());
        }
    }

    private void FixedUpdate()
    {
        if (is_attack_active)
        {
            player.transform.rotation = GetNewRotation(input_cache);
            player.rb.AddForce(player.transform.forward * DashForce, ForceMode.Force);
        }
    }

    private IEnumerator StunTimer()
    {
        is_attack_active = true;
        yield return new WaitForSeconds(DashDuration);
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
