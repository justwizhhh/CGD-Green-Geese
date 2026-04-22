using UnityEngine;

public class PlayerDisabler : MonoBehaviour
{
    // Disables the player's input if they collide with this object

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            other.GetComponent<PlayerController>().IsActive = false;
        }
    }
}
