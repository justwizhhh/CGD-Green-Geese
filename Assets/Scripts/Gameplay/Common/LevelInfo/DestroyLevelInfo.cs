using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class DestroyLevelInfo : MonoBehaviour
{
    // -----------------------------
    //
    // This object stores references to other destroy-phase-related objects in the scene and passes it onto the GameplayController
    //
    // -----------------------------

    public List<Transform> PlayerSpawnPoints = new List<Transform>();

    [Space(15)]
    public CinemachineCamera GameplayCamera;
    public CinemachineTargetGroup GameplayCameraTargets;
    public List<CinemachineBrain> GameplayCameraBrains = new List<CinemachineBrain>();

    [Space(10)]
    public List<GameObject> ArenaLayouts = new List<GameObject>();

    public void InitialiseIntro(List<PlayerController> players)
    {
        Shader.SetGlobalInteger("_GlobalSeachArena", 0);

        // Load a randomised arena layout
        foreach (GameObject arena in ArenaLayouts)
        {
            arena.SetActive(false);
        }
        ArenaLayouts[Random.Range(0, ArenaLayouts.Count)].SetActive(true);

        // Ready players into position
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];

            player.transform.position = PlayerSpawnPoints[i].position;
            player.transform.rotation = PlayerSpawnPoints[i].rotation;
            player.rb.linearVelocity = Vector3.zero;
            player.AssignCamera(GameplayCameraBrains[i]);
            GameplayCameraTargets.AddMember(player.transform, 1, 1);
        }
    }

    public void InitialiseOutro()
    {

    }
}
