using UnityEngine;

public class SlipperyPuddle : PetrolPumpPuddle
{
    [Space(10)]
    public float SlipSpinSpeed;

    private void FixedUpdate()
    {
        // Make the player spin around if they are moving too quickly
        if (containing_players.Count != 0)
        {
            //for each player in puddle, add torque
            foreach (var player in containing_players)
            {
                player.rb.AddTorque(Vector3.up * (player.rb.linearVelocity.sqrMagnitude * SlipSpinSpeed), ForceMode.Force);
            }
        }
    }
}
