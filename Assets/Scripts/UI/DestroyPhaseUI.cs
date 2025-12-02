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

    private List<PlayerIconUI> player_icons = new List<PlayerIconUI>();
    private CinemachineCamera cam;
    private GameplayController gameplay;

    private void Awake()
    {
        gameplay = transform.parent.GetComponentInParent<GameplayController>();
    }

    private void OnEnable()
    {
        gameplay.m_UpdateTimeUI.AddListener(UpdateTimeUI);
    }

    private void OnDisable()
    {
        gameplay.m_UpdateTimeUI.RemoveListener(UpdateTimeUI);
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
}
