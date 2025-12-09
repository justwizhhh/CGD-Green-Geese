using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class SearchLevelInfo : MonoBehaviour
{
    // -----------------------------
    //
    // This object stores references to other search-phase-related objects in the scene and passes it onto the GameplayController
    //
    // -----------------------------

    public List<Transform> PlayerSpawnPoints = new List<Transform>();

    [Space(15)]
    [Header("Camera Settings")]
    public CinemachineCamera GameplayCameraPrefab;
    public CinemachineBrain GameplayCameraBrainPrefab;
    public LayerMask Player1CameraMasks;
    public LayerMask Player2CameraMasks;

    [Space(10)]
    public CinemachineCamera OutroCamera;
    public CinemachineBrain OutroCameraBrain;

    private RandomSpawner spawner;

    [HideInInspector] public List<CinemachineCamera> cameras = new List<CinemachineCamera>();
    [HideInInspector] public List<CinemachineBrain> brains = new List<CinemachineBrain>();

    public void InitialiseIntro(List<PlayerController> players)
    {
        OutroCamera.gameObject.SetActive(false);

        spawner = FindFirstObjectByType<RandomSpawner>();

        for (int i = 0; i < players.Count; i++)
        {
            var player = players[i];
            player.transform.position = PlayerSpawnPoints[i].position;
            player.transform.rotation = PlayerSpawnPoints[i].rotation;

            var new_cam = Instantiate(GameplayCameraPrefab);
            var new_brain = Instantiate(GameplayCameraBrainPrefab);
            player.AssignCamera(new_brain);
            new_cam.Target.TrackingTarget = player.transform;
            new_cam.Target.LookAtTarget = player.transform;

            if (players[i]._owner == Owner.Player1)
            {
                // Player 1 camera
                new_brain.ChannelMask = OutputChannels.Channel01;
                new_cam.OutputChannel = OutputChannels.Channel01;
                new_brain.OutputCamera.rect = new Rect(-0.5f, 0, 1, 1);
            }
            else
            {
                // Player 2 camera
                new_brain.ChannelMask = OutputChannels.Channel02;
                new_cam.OutputChannel = OutputChannels.Channel02;
                new_brain.OutputCamera.rect = new Rect(0.5f, 0, 1, 1);
                //new_brain.GetComponent<AudioListener>().enabled = false;
            }

            cameras.Add(new_cam);
            brains.Add(new_brain);
        }
    }

    public void EnableCameras()
    {
        foreach (CinemachineCamera cam in cameras)
        {
            cam.gameObject.SetActive(true);
        }

        OutroCamera.gameObject.SetActive(false);
        OutroCameraBrain.gameObject.SetActive(false);
    }

    public void InitialiseOutro()
    {
        foreach (CinemachineBrain cam in brains)
        {
            cam.gameObject.SetActive(false);
        }

        OutroCamera.gameObject.SetActive(true);
        OutroCameraBrain.gameObject.SetActive(true);
    }

    public void EnableSpawner()
    {
        spawner.gameObject.SetActive(true);
    }
    public void DisableSpawner()
    {
        spawner.StopAllCoroutines();
        spawner.gameObject.SetActive(false);
    }
}
