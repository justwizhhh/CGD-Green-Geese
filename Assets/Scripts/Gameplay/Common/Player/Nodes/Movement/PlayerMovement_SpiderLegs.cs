using UnityEngine;

public class PlayerMovement_SpiderLegs : BasePlayerMovementNode
{
    private Quaternion GetRotationFromInput(Vector2 input)
    {
        Vector3 dir = new Vector3(input.x, 0f, input.y).normalized;
        return Quaternion.LookRotation(dir, Vector3.up);
    }


    public override void OnMove(Vector2 input)
    {
        if (input.magnitude > 0.3f)
        {
            Quaternion targetRotation = GetRotationFromInput(input);
            player.rb.rotation = Quaternion.Lerp(player.rb.rotation, targetRotation, MaxTurnSpeed);

            Vector3 forward = player.transform.forward * input.magnitude;

            if (player.rb.linearVelocity.sqrMagnitude < MaxMoveSpeed)
            {
                player.rb.AddForce(
                    forward * MoveForce,
                    ForceMode.Acceleration);
            }
        }
        else
        {
            Vector3 vel = player.rb.linearVelocity;
            if (new Vector3(vel.x, 0, vel.z).sqrMagnitude > 0)
            {
                Vector3 oppositeForce = (vel * -1) * (DecelerationTime * Time.fixedDeltaTime);

                player.rb.AddForce(new Vector3(oppositeForce.x, 0, oppositeForce.z), ForceMode.Acceleration);
            }
        }
    }
}
