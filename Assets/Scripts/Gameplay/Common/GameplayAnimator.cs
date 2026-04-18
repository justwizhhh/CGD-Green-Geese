using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GameplayAnimator : MonoBehaviour
{
    [Header("Search Phase Assets")]
    public SceneTransitionMagnet Search_OutroMagnetPrefab;

    [Space(10)]
    [Header("Destroy Phase Assets")]
    public DestroyIntroMagnet Destroy_IntroMagnetPrefab;

    [Space(10)]
    public Color Destroy_SuddenDeathFlashColor;
    public bool Destroy_SuddenDeathActive;
    public float Destroy_SuddenDeathFadeState;

    // Object/component references
    private List<SceneTransitionMagnet> search_outro_magnets = new List<SceneTransitionMagnet>();
    private List<DestroyIntroMagnet> destroy_intro_magnets = new List<DestroyIntroMagnet>();
    private List<PlayerController> players_cache = new List<PlayerController>();

    private Volume pp_volume;
    private ColorAdjustments color_adjustments;

    private Animator animator;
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
            gameplay.m_DestroyPhaseSuddenDeath.AddListener(Destroy_SuddenDeathFlashing);

            animator = GetComponent<Animator>();
        }
    }

    private void OnDisable()
    {
        if (gameplay != null)
        {
            gameplay.m_SearchPhaseStarted.RemoveListener(Search_CreateOutroMagnets);
            gameplay.m_SearchPhaseEnded.RemoveListener(Search_PlayOutro);

            gameplay.m_DestroyPhaseStarted.RemoveListener(Destroy_DestroyOutroMagnets);
            gameplay.m_DestroyPhaseSuddenDeath.RemoveListener(Destroy_SuddenDeathFlashing);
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
        search_outro_magnets.Clear();
        foreach (PlayerController player in players)
        {
            var magnet = Instantiate(Search_OutroMagnetPrefab);
            search_outro_magnets.Add(magnet);
            magnet.AssignPlayer(player);
            magnet.gameObject.SetActive(false);
        }

        players_cache = players;
    }

    public void Search_PlayOutro()
    {
        foreach (SceneTransitionMagnet magnet in search_outro_magnets)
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
        foreach (SceneTransitionMagnet magnet in search_outro_magnets)
        {
            magnet.DisablePull();
        }

        destroy_intro_magnets.Clear();
        foreach (PlayerController player in players_cache)
        {
            var magnet = Instantiate(Destroy_IntroMagnetPrefab);
            destroy_intro_magnets.Add(magnet);
            magnet.AssignPlayer(player);
        }
    }

    [ContextMenu("DEBUG - Trigger Sudden Death Flashing")]
    public void Destroy_SuddenDeathFlashing()
    {
        animator.SetTrigger("SuddenDeath");
    }

    public void Update()
    {
        if (Destroy_SuddenDeathActive)
        {
            if (color_adjustments != null)
            {
                pp_volume.enabled = false;
                pp_volume.enabled = true;

                color_adjustments.colorFilter.value = Color.Lerp(
                    Color.white,
                    Destroy_SuddenDeathFlashColor,
                    Destroy_SuddenDeathFadeState);
            }
            else
            {
                pp_volume = GetComponentInChildren<Volume>();
                pp_volume.profile.TryGet(out color_adjustments);
            }
        }
    }
}
