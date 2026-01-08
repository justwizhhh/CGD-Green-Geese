using System.Collections;
using UnityEngine;

public class MovementAction_Jump : BaseMovementAction
{
    // ------------------------------------
    //
    // Player Movement Action - self-explanatory
    //
    // ------------------------------------

    public float JumpForce;
    public float JumpCooldownTime;
    public bool IsMovementDisabled;
    // TO-DO: add forward force variable for later use on the spring node

    private bool is_on_cooldown;
    private bool check_for_ground;

    public void Jump()
    {
        if (!is_on_cooldown)
        {
            GetPlayerRefs();
            player.rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            if (IsMovementDisabled)
            {
                player.IsMovementActive = false;
                check_for_ground = true;
            }

            StartCoroutine(CooldownTimer());
        }
    }

    private void Update()
    {
        if (check_for_ground)
        {
            if (movement_node.IsGrounded)
            {
                check_for_ground = false;
                player.IsMovementActive = true;
            }
        }
    }

    private IEnumerator CooldownTimer()
    {
        is_on_cooldown = true;
        yield return new WaitForSeconds(JumpCooldownTime);
        is_on_cooldown = false;
    }
}
