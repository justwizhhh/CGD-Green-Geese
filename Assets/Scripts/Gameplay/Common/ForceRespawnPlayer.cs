using UnityEngine;

public class ForceRespawnPlayer : MonoBehaviour
{
    [SerializeField] private Transform fallbackSpawn;
    private void OnTriggerEnter(Collider other)
    {
        RespawnPlayer(other.GetComponentInParent<PlayerController>());
    }

    private void RespawnPlayer(PlayerController player)
    {
        if (player == null)
            return;

        player.transform.SetPositionAndRotation(fallbackSpawn.position, fallbackSpawn.rotation);
        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
