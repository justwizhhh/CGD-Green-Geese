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

    public CinemachineCamera GameplayCamera;
    public CinemachineTargetGroup GameplayCameraTargets;
}
