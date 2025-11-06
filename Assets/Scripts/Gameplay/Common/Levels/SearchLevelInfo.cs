using NUnit.Framework;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class SearchLevelInfo : MonoBehaviour
{
    // -----------------------------
    //
    // Thsi object stores references to other search-phase-related objects in the scene and passes it onto the GameplayController
    //
    // -----------------------------

    public List<Transform> PlayerSpawnPoints = new List<Transform>();
    
    public CinemachineCamera GameplayCamera;
    public CinemachineTargetGroup GameplayCameraTargets;
    public CinemachineCamera OutroCamera;
}
