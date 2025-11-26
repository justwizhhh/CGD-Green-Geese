using UnityEngine;

public class SlipperyPuddle : PetrolPumpPuddle
{
    [Space(10)]
    public float SlipSpinSpeed;

    private void FixedUpdate()
    {
        // Make the player spin around if they are moving too quickly
        if (players.Count != 0)
        {
            foreach (var player in players)
            {
                Rigidbody rb = player.GetComponent<Rigidbody>();

                rb.AddTorque(Vector3.up * (rb.linearVelocity.sqrMagnitude * SlipSpinSpeed), ForceMode.Force);
            }
        }
    }
}
