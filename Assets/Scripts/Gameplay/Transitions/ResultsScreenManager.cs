using System.Collections.Generic;
using UnityEngine;

public class ResultsScreenManager : MonoBehaviour
{
    public List<Transform> PlayerSpawnPoints = new List<Transform>();

    public void Initialise(List<PlayerController> players)
    {
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];
            player.transform.position = PlayerSpawnPoints[i].position;
            player.transform.rotation = PlayerSpawnPoints[i].rotation;
        }
    }
}
