using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class DestroyPhaseUI : MonoBehaviour
{
    // -----------------------------
    //
    // This class stores events and object references for updating the Destroy Phase's UI
    //
    // -----------------------------

    public TMP_Text TimerUI;
    public TMP_Text RoundUI;

    [Space(10)]
    public TMP_Text EndOfRoundPlayerUI;
    public TMP_Text EndOfGamePlayerUI;

    private List<PlayerIconUI> player_icons = new List<PlayerIconUI>();
    private CinemachineCamera cam;
    private GameplayController gameplay;

    private void Awake()
    {
        gameplay = transform.parent.GetComponentInParent<GameplayController>();
    }

    private void OnEnable()
    {
        gameplay.UpdateTimeUI.AddListener(UpdateTimeUI);
        gameplay.UpdateRoundUI.AddListener(UpdateRoundUI);
        gameplay.RoundCompleted.AddListener(UpdateRoundCompletedUI);
        gameplay.GameCompleted.AddListener(UpdateGameCompletedUI);
    }

    private void OnDisable()
    {
        gameplay.UpdateTimeUI.RemoveListener(UpdateTimeUI);
        gameplay.UpdateRoundUI.RemoveListener(UpdateRoundUI);
        gameplay.RoundCompleted.RemoveListener(UpdateRoundCompletedUI);
        gameplay.GameCompleted.RemoveListener(UpdateGameCompletedUI);
    }

    // ---------------------------
    //
    // Utility functions
    //
    // ---------------------------

    private string GenerateTimeString(float time)
    {
        float seconds = Mathf.FloorToInt(time);

        return seconds.ToString().PadLeft(2, '0');
    }

    public void GetNewCameras(List<CinemachineBrain> cameras)
    {
        for (int i = 0; i < cameras.Count; i++)
        {
            player_icons[i].AssignCamera(cameras[i]);
        }
    }

    // ---------------------------
    //
    // UI-updating events
    //
    // ---------------------------

    private void UpdateTimeUI(float new_time)
    {
        if (new_time <= 0)
        {
            TimerUI.text = "00";
        }
        else
        {
            TimerUI.text = GenerateTimeString(new_time);
        }
    }

    private void UpdateRoundUI(int new_round)
    {
        RoundUI.text = new_round.ToString();
    }

    public void EnablePlayerIcons()
    {
        player_icons = transform.parent.GetComponentsInChildren<PlayerIconUI>(true).ToList();
        foreach (PlayerIconUI icon in player_icons)
        {
            icon.gameObject.SetActive(true);
        }
    }

    public void DisablePlayerIcons()
    {
        foreach (PlayerIconUI icon in player_icons)
        {
            icon.gameObject.SetActive(false);
        }
    }

    private void UpdateRoundCompletedUI(int winning_player)
    {
        Debug.Log("Blahhh");
        if (winning_player == -1)
        {
            EndOfRoundPlayerUI.text = "No contest...";
        }
        else
        {
            EndOfRoundPlayerUI.text = "Player " + winning_player.ToString() + " is defeated!";
        }
    }

    private void UpdateGameCompletedUI(int winning_player)
    {
        if (winning_player == -1)
        {
            EndOfGamePlayerUI.text = "It's... a draw!?";
        }
        else
        {
            EndOfGamePlayerUI.text = "Player " + winning_player.ToString() + " wins!!!";
        }
    }
}
