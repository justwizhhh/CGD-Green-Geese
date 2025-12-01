using UnityEngine;

public class PlayerMovement_SpiderLegs : BasePlayerMovementNode
{
    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        player.rb.linearDamping = 1;
    }

    private Quaternion GetRotationFromInput(Vector2 input)
    {
        Vector3 dir = new Vector3(input.x, 0f, input.y).normalized;
        return Quaternion.LookRotation(dir, Vector3.up);
    }

    public override void OnMove(Vector2 input)
    {
        float force = !is_grounded ? MidairMoveForce : MoveForce;
        float turn_speed = !is_grounded ? MidairTurnSpeed : TurnSpeed;

        if (input.magnitude > 0.3f)
        {
            Quaternion targetRotation = GetRotationFromInput(input);
            player.rb.rotation = Quaternion.Lerp(player.rb.rotation, targetRotation, turn_speed);

            Vector3 forward = player.transform.forward * input.magnitude;

            if (player.rb.linearVelocity.sqrMagnitude < MaxMoveSpeed)
            {
                player.rb.AddForce(
                    forward * force,
                    ForceMode.Acceleration);
            }
        }
    }
}
