using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class DestroyPhaseUI : MonoBehaviour
{
    // -----------------------------
    //
    // This class stores events and object references for updating the Destroy Phase's UI
    //
    // -----------------------------

    public int FlashingTime;
    public float FlashingTimeDelay;
    public Color FlashingTimeColor;

    [Space(10)]
    public TMP_Text TimerUI;
    public TMP_Text RoundUI;
    public TMP_Text EndOfRoundPlayerUI;

    [Space(10)]
    public RectTransform Player1ScoreUI;
    public RectTransform Player2ScoreUI;

    private bool is_timer_flashing;
    private float player_score_width;

    private List<PlayerIconUI> player_icons = new List<PlayerIconUI>();
    private GameplayController gameplay;
    private Animator gameplay_anim;

    private void Awake()
    {
        gameplay = transform.parent.GetComponentInParent<GameplayController>();
        gameplay_anim = gameplay.GetComponent<Animator>();

        player_score_width = Player1ScoreUI.sizeDelta.x;

        Player1ScoreUI.sizeDelta = new Vector2(0, Player1ScoreUI.sizeDelta.y);
        Player2ScoreUI.sizeDelta = new Vector2(0, Player2ScoreUI.sizeDelta.y);
    }

    private void OnEnable()
    {
        is_timer_flashing = false;
        TimerUI.color = Color.white;

        gameplay.m_UpdateTimeUI.AddListener(UpdateTimeUI);
        gameplay.m_UpdateRoundUI.AddListener(UpdateRoundUI);

        gameplay.m_DestroyPhaseSuddenDeath.AddListener(ShowSuddenDeath);
        gameplay.m_RoundCompleted.AddListener(UpdateRoundCompletedUI);
    }

    private void OnDisable()
    {
        gameplay.m_UpdateTimeUI.RemoveListener(UpdateTimeUI);
        gameplay.m_UpdateRoundUI.RemoveListener(UpdateRoundUI);

        gameplay.m_DestroyPhaseSuddenDeath.RemoveListener(ShowSuddenDeath);
        gameplay.m_RoundCompleted.RemoveListener(UpdateRoundCompletedUI);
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

            is_timer_flashing = false;
            TimerUI.color = Color.white;
            StopCoroutine(TimerFlashTimer());
        }
        else
        {
            TimerUI.text = GenerateTimeString(new_time);
        }

        if (new_time <= FlashingTime + 1 && !is_timer_flashing)
        {
            StartCoroutine(TimerFlashTimer());
            is_timer_flashing = true;
        }
    }

    private IEnumerator TimerFlashTimer()
    {
        while (enabled)
        {
            TimerUI.color = Color.white;
            yield return new WaitForSeconds(FlashingTimeDelay);

            TimerUI.color = FlashingTimeColor;
            yield return new WaitForSeconds(FlashingTimeDelay);
        }
    }
    private void UpdateRoundUI(int new_round)
    {
        RoundUI.text = new_round.ToString();
    }

    public void UpdatePlayerScoreUI(List<int> player_scores)
    {
        float width_chunk = player_score_width / gameplay.MaxPlayerPoints;

        Player1ScoreUI.sizeDelta = new Vector2(player_scores[0] * width_chunk, Player1ScoreUI.sizeDelta.y);
        Player2ScoreUI.sizeDelta = new Vector2(player_scores[1] * width_chunk, Player2ScoreUI.sizeDelta.y);
    }

    private void UpdateRoundCompletedUI(int winning_player, List<int> player_scores)
    {
        if (winning_player == -1)
        {
            EndOfRoundPlayerUI.text = "Time out!";
        }
        else
        {
            EndOfRoundPlayerUI.text = "Player " + winning_player.ToString() + " wins!";

            float width_chunk = player_score_width / gameplay.MaxPlayerPoints;

            Player1ScoreUI.sizeDelta = new Vector2(player_scores[0] * width_chunk, Player1ScoreUI.sizeDelta.y);
            Player2ScoreUI.sizeDelta = new Vector2(player_scores[1] * width_chunk, Player2ScoreUI.sizeDelta.y);
        }
    }

    private void ShowSuddenDeath()
    {
        gameplay_anim.SetTrigger("SuddenDeathStart");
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
