using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class DestroyLevelInfo : MonoBehaviour
{
    // -----------------------------
    //
    // Thsi object stores references to other destroy-phase-related objects in the scene and passes it onto the GameplayController
    //
    // -----------------------------

    public List<Transform> PlayerSpawnPoints = new List<Transform>();

    [Space(15)]
    public CinemachineCamera GameplayCamera;
    public CinemachineTargetGroup GameplayCameraTargets;
    public List<CinemachineBrain> GameplayCameraBrains = new List<CinemachineBrain>();

    public void InitialiseIntro(List<PlayerController> players)
    {
        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];
            player.transform.position = PlayerSpawnPoints[i].position;
            player.transform.rotation = PlayerSpawnPoints[i].rotation;
            GameplayCameraTargets.AddMember(player.transform, 1, 1);
        }
    }

    public void InitialiseOutro()
    {

    }
}
