using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SearchLevelInfo : MonoBehaviour
{
    // -----------------------------
    //
    // This object stores references to other search-phase-related objects in the scene and passes it onto the GameplayController
    //
    // -----------------------------

    public Transform[] PlayerSpawnPoints 
    {
        get 
        {
            return currentArenaVarient.spawn_player_positions;
        }
    }

    //public List<Transform> PlayerSpawnPoints = new List<Transform>();
    public List<SearchPhaseVariant> searchArenaVariants = new List<SearchPhaseVariant>();

    [HideInInspector] public SearchPhaseVariant currentArenaVarient;
    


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

        GenerateRandomLevel();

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
                new_brain.GetComponent<PlayerSplitScreenTransparency>().playerID = (int)Owner.Player1;
            }
            else
            {
                // Player 2 camera
                new_brain.ChannelMask = OutputChannels.Channel02;
                new_cam.OutputChannel = OutputChannels.Channel02;
                new_brain.OutputCamera.rect = new Rect(0.5f, 0, 1, 1);
                new_brain.GetComponent<PlayerSplitScreenTransparency>().playerID = (int)Owner.Player2;
                //new_brain.GetComponent<AudioListener>().enabled = false;
            }

            Shader.SetGlobalInteger("_GlobalSeachArena", 1);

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

    public void GenerateRandomLevel() 
    {
        foreach(SearchPhaseVariant variant in searchArenaVariants) 
        {
            variant.gameObject.SetActive(false);
        }

        currentArenaVarient = searchArenaVariants[Random.Range(0, searchArenaVariants.Count)];
        currentArenaVarient.gameObject.SetActive(true);
    }

    public void InitialiseOutro()
    {
        foreach (CinemachineBrain cam in brains)
        {
            cam.gameObject.SetActive(false);
        }

        Shader.SetGlobalInteger("_GlobalSeachArena", 0);

        OutroCamera.gameObject.SetActive(true);
        OutroCamera.transform.position = currentArenaVarient.end_phase_camera.position;
        OutroCamera.transform.rotation = currentArenaVarient.end_phase_camera.rotation;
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
