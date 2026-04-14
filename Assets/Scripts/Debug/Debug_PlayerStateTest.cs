using UnityEngine;

public class Debug_PlayerStateTest : MonoBehaviour
{
    public BasePlayerState PlayerState;
    public float StateDuration;

    // Test assigning and removing player states on players

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player;
        other.TryGetComponent(out player);
        if (player != null)
        {
            player.AssignPlayerState(PlayerState, StateDuration, 0);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerController player;
        other.TryGetComponent(out player);
        if (player != null)
        {
            player.RemovePlayerState(PlayerState);
        }
    }
}
