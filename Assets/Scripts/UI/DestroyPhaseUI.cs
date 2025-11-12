using TMPro;
using Unity.VisualScripting;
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

    private GameplayController gameplay;

    private void Awake()
    {
        gameplay = transform.parent.GetComponentInParent<GameplayController>();
    }

    private void OnEnable()
    {
        gameplay.UpdateTimeUI.AddListener(UpdateTimeUI);
        gameplay.UpdateRoundUI.AddListener(UpdateRoundUI);
    }

    private void OnDisable()
    {
        gameplay.UpdateTimeUI.RemoveListener(UpdateTimeUI);
        gameplay.UpdateRoundUI.RemoveListener(UpdateRoundUI);
    }

    // ---------------------------
    //
    // Utility functions
    //
    // ---------------------------

    private string GenerateTimeString(float time)
    {
        float minutes = Mathf.FloorToInt(time / 60f);
        float seconds = Mathf.FloorToInt(time % 60f);
        float milliseconds = Mathf.FloorToInt((time * 100f) % 100f);

        return string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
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
            TimerUI.text = "00:00:00";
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
}
