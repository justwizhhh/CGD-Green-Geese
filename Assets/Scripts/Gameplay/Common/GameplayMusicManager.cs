using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameplayMusicManager : MonoBehaviour
{
    // -----------------------------
    //
    // Class for triggering different music/sound cues during phase transitions of a full round
    //
    // -----------------------------

    private bool search_first_trigger = true;
    private bool destroy_first_trigger = true;

    [Space(10)]
    [Header("Music")]
    [SerializeField] FMODUnity.EventReference DestroyMusicEvent;
    FMOD.Studio.EventInstance DestroyMusic;
    [SerializeField] FMODUnity.EventReference SearchMusicEvent;
    FMOD.Studio.EventInstance SearchMusic;
    [SerializeField] FMODUnity.EventReference SuddenDeathMusicEvent;
    FMOD.Studio.EventInstance SuddenDeathMusic;
    [SerializeField] FMODUnity.EventReference GameOverJingleEvent;

    private GameplayController gameplay;

    private void OnEnable()
    {
        gameplay = GetComponent<GameplayController>();

        DestroyMusic = FMODUnity.RuntimeManager.CreateInstance(DestroyMusicEvent);
        SearchMusic = FMODUnity.RuntimeManager.CreateInstance(SearchMusicEvent);
        SuddenDeathMusic = FMODUnity.RuntimeManager.CreateInstance(SuddenDeathMusicEvent);

        gameplay.m_SearchPhaseStarted.AddListener(LoadSearchPhaseMusic);
        gameplay.m_SearchPhaseEnded.AddListener(UnloadSearchPhaseMusic);
        gameplay.m_DestroyPhaseStarted.AddListener(LoadDestroyPhaseMusic);
        gameplay.m_RoundCompleted.AddListener(UnloadDestroyPhaseMusic);
        gameplay.m_DestroyPhaseSuddenDeath.AddListener(LoadSuddenDeathMusic);
        gameplay.m_DestroyPhaseEnded.AddListener(LoadGameCompleteMusic);
        gameplay.m_ResultsScreenLoaded.AddListener(LoadResultsScreenMusic);
    }

    private void OnDisable()
    {
        gameplay.m_SearchPhaseStarted.RemoveListener(LoadSearchPhaseMusic);
        gameplay.m_SearchPhaseEnded.RemoveListener(UnloadSearchPhaseMusic);
        gameplay.m_DestroyPhaseStarted.RemoveListener(LoadDestroyPhaseMusic);
        gameplay.m_RoundCompleted.RemoveListener(UnloadDestroyPhaseMusic);
        gameplay.m_DestroyPhaseSuddenDeath.RemoveListener(LoadSuddenDeathMusic);
        gameplay.m_DestroyPhaseEnded.RemoveListener(LoadGameCompleteMusic);
        gameplay.m_ResultsScreenLoaded.RemoveListener(LoadResultsScreenMusic);
    }

    private void LoadSearchPhaseMusic(List<PlayerController> players, List<CinemachineCamera> cameras)
    {
        SearchMusic.setParameterByName("Search Music - Loop", 1.0f);
        if (search_first_trigger)
        {
            Debug.Log("MUSIC TRIGGER - Search Phase Start (first time)");

            SearchMusic.start();
            

            search_first_trigger = false;
        }
        else
        {
            Debug.Log("MUSIC TRIGGER - Search Phase Start");
            int startpoint = Random.Range(1, 4);
            SearchMusic.start();
            SearchMusic.setParameterByName("Search Music - To B", 0.0f);
            SearchMusic.setParameterByName("Search Music - To C", 0.0f);
            switch (startpoint)
            {
                case 1:
                    break;
                case 2:
                    SearchMusic.setParameterByName("Search Music - To B", 1.0f);
                    break;
                case 3:
                    SearchMusic.setParameterByName("Search Music - To C", 1.0f);
                    break;
                default:
                    break;

            }
        }

        // Start playing search phase music here - function parameters can be ignored here
    }

    private void UnloadSearchPhaseMusic()
    {
        Debug.Log("MUSIC TRIGGER - Search Phase End");
        SearchMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        // Start fade-out for search phase music here
    }

    private void LoadDestroyPhaseMusic()
    {
        DestroyMusic.setParameterByName("Destroy Music - Loop", 1.0f);

        if (destroy_first_trigger)
        {
            Debug.Log("MUSIC TRIGGER - Destroy Phase Start (first time)");
            DestroyMusic.start();
            DestroyMusic.setParameterByName("Destroy Music - Loop", 1.0f);

            destroy_first_trigger = false;
        }
        else
        {
            Debug.Log("MUSIC TRIGGER - Destroy Phase Start");
            DestroyMusic.start();
            DestroyMusic.setParameterByName("Round 2", 1.0f);
        }
        // Start playing destroy phase music here
    }

    private void LoadSuddenDeathMusic()
    {
        Debug.Log("MUSIC TRIGGER - Sudden Death");
        DestroyMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        SuddenDeathMusic.start();
        // Start playing sudden death music here
    }

    private void UnloadDestroyPhaseMusic(int winning_player, List<int> player_score)
    {
        Debug.Log("MUSIC TRIGGER - Destroy Phase End");
        DestroyMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        SuddenDeathMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        // Start fade-out for destroy phase music here - function parameters can be ignored here
    }

    private void LoadGameCompleteMusic(int winning_player)
    {
        
        Debug.Log("MUSIC TRIGGER - Game Completed");
        // Start fade-out for destroy phase music here - function parameters can be ignored here
        // Here the game is completed, and we're just about to transition into the results screen
    }

    private void LoadResultsScreenMusic()
    {
        StopAllAudio();
        Debug.Log("MUSIC TRIGGER - Results Screen Loaded");
        FMODUnity.RuntimeManager.PlayOneShot(GameOverJingleEvent);
        // Start playing results screen music here
    }

    private void StopAllAudio()
    {
        FMODUnity.RuntimeManager.GetBus("Bus:/Music").stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
        FMODUnity.RuntimeManager.GetBus("Bus:/Sounds").stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }
}
