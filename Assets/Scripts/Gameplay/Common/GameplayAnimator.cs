using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class GameplayAnimator : MonoBehaviour
{
    [Header("Search Phase Assets")]
    public SceneTransitionMagnet Search_OutroMagnetPrefab;

    // Object/component references
    private List<SceneTransitionMagnet> outro_magnets = new List<SceneTransitionMagnet>();
    private GameplayController gameplay;

    private IEnumerator Start()
    {
        while (GameplayController.instance == null)
            yield return null;

        gameplay = GameplayController.instance;

        if (gameplay != null)
        {
            gameplay.m_SearchPhaseStarted.AddListener(Search_CreateOutroMagnets);
            gameplay.m_SearchPhaseEnded.AddListener(Search_PlayOutro);

            gameplay.m_DestroyPhaseStarted.AddListener(Destroy_DestroyOutroMagnets);
        }
    }

    private void OnDisable()
    {
        if (gameplay != null)
        {
            gameplay.m_SearchPhaseStarted.RemoveListener(Search_CreateOutroMagnets);
            gameplay.m_SearchPhaseEnded.RemoveListener(Search_PlayOutro);

            gameplay.m_DestroyPhaseStarted.RemoveListener(Destroy_DestroyOutroMagnets);
        }
    }

    // -----------------------------
    //
    // Search phase animation sequences
    //
    // -----------------------------

    // Pool all of the magnet objects that will pick up the players at the end of Search
    public void Search_CreateOutroMagnets(List<PlayerController> players, List<CinemachineCamera> cameras)
    {
        outro_magnets.Clear();
        foreach (PlayerController player in players)
        {
            var magnet = Instantiate(Search_OutroMagnetPrefab);
            outro_magnets.Add(magnet);
            magnet.AssignPlayer(player);
            magnet.gameObject.SetActive(false);
        }
    }

    public void Search_PlayOutro()
    {
        foreach (SceneTransitionMagnet magnet in outro_magnets)
        {
            magnet.gameObject.SetActive(true);
            magnet.PlayIntroAnim();
        }
    }

    // -----------------------------
    //
    // Destroy phase animation sequences
    //
    // -----------------------------

    public void Destroy_DestroyOutroMagnets()
    {
        foreach (SceneTransitionMagnet magnet in outro_magnets)
        {
            magnet.DisablePull();
        }
    }
}
