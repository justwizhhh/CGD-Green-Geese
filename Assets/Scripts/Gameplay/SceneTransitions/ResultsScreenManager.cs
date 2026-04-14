using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class ResultsScreenManager : MonoBehaviour
{
    public List<Transform> PlayerSpawnPoints = new List<Transform>();

    [SerializeField] private GameObject[] loseSequences;
    [SerializeField] private GameObject podium;

    [SerializeField] private EventReference WinJingle;

    private void Awake()
    {
        podium.gameObject.SetActive(false);

        foreach (GameObject go in loseSequences)
        {
            go.SetActive(false);
        }
    }

    private void Start()
    {
        if (!WinJingle.IsNull)
        {
            RuntimeManager.PlayOneShot(WinJingle);
        }
    }

    public void Initialise(List<PlayerController> players, int winner)
    {
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];

            GameObject sequence;
            if (i != winner) 
            {
                sequence = loseSequences[Random.Range(0, loseSequences.Length)];
            }
            else 
            {
                sequence = podium;
            }

            sequence.gameObject.SetActive(true);

            sequence.transform.position = PlayerSpawnPoints[i].position;
            sequence.transform.rotation = PlayerSpawnPoints[i].rotation;

            player.transform.position = PlayerSpawnPoints[i].position;
            player.transform.rotation = PlayerSpawnPoints[i].rotation;
        }
    }
}
