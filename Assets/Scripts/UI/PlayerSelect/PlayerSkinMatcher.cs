using UnityEngine;

public class PlayerSkinMatcher : MonoBehaviour
{
    // This is attached to a 'UI Preview' version of the player, and used to store the
    // actual Gameplay version of the player for that matching skin, for 'GameplayController'
    // to use at the start of the game

    public PlayerController GameplayPlayerPrefab;
}
