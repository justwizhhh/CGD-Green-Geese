using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class ResultsScreenManager : MonoBehaviour
{
    public List<Transform> PlayerSpawnPoints = new List<Transform>();

    [SerializeField] private EventReference WinJingle;

    private void Start()
    {
        if (!WinJingle.IsNull)
        {
            RuntimeManager.PlayOneShot(WinJingle);
        }
    }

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
