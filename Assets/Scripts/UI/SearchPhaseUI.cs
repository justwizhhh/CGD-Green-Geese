using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class SearchPhaseUI : MonoBehaviour
{
    // -----------------------------
    //
    // This class stores events and object references for updating the Search Phase's UI
    //
    // -----------------------------

    public int FlashingTime;
    public float FlashingTimeDelay;
    public Color FlashingTimeColor;

    [Space(10)]
    public TMP_Text TimerUI;
    public TMP_Text RoundUI;

    [Space(10)]
    public RectTransform Player1ScoreUI;
    public RectTransform Player2ScoreUI;

    [Space(10)]
    public PlayerIconUI PlayerIconUIPrefab;

    private bool is_timer_flashing;
    private float player_score_width;

    private List<PlayerIconUI> player_icons = new List<PlayerIconUI>();
    private GameplayController gameplay;

    private void Awake()
    {
        gameplay = transform.parent.GetComponentInParent<GameplayController>();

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

        gameplay.m_SearchPhaseStarted.AddListener(CreatePlayerIconUI);
        gameplay.m_RoundStarted.AddListener(UpdatePlayerScoreUI);
    }

    private void OnDisable()
    {
        gameplay.m_UpdateTimeUI.RemoveListener(UpdateTimeUI);
        gameplay.m_UpdateRoundUI.RemoveListener(UpdateRoundUI);

        gameplay.m_SearchPhaseStarted.RemoveListener(CreatePlayerIconUI);
        gameplay.m_RoundStarted.RemoveListener(UpdatePlayerScoreUI);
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
        for (int i = 0; i < player_icons.Count; i++)
        {
            player_icons[i].AssignCamera(cameras[i]);
        }
    }

    public void DeletePlayerIcons()
    {
        foreach (var icon in player_icons)
        {
            Destroy(icon.gameObject);
        }
        player_icons.Clear();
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

    private void UpdatePlayerScoreUI(List<int> player_scores)
    {
        float width_chunk = player_score_width / gameplay.MaxPlayerPoints;
        
        Player1ScoreUI.sizeDelta = new Vector2(player_scores[0] * width_chunk, Player1ScoreUI.sizeDelta.y);
        Player2ScoreUI.sizeDelta = new Vector2(player_scores[1] * width_chunk, Player2ScoreUI.sizeDelta.y);
    }

    private void CreatePlayerIconUI(List<PlayerController> players, List<CinemachineCamera> player_cameras)
    {
        player_icons.Clear();
        for (int i = 0; i < players.Count; i++)
        {
            var new_icon = Instantiate(PlayerIconUIPrefab, transform.parent);
            new_icon.AssignPlayer(players[i]._owner, player_cameras[i], gameplay);

            player_icons.Add(new_icon);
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

    public void UpdatePlayerIconText(int winning_player_id)
    {
        if (winning_player_id == -1)
        {
            for (int i = 0; i < player_icons.Count; i++)
            {
                player_icons[i].UpdateWinningPlayer(false);
            }
        }
        else
        {
            // Only show which player is winning if there is NO tie in score
            for (int i = 0; i < player_icons.Count; i++)
            {
                if (winning_player_id == i)
                {
                    player_icons[i].UpdateWinningPlayer(true);
                }
                else
                {
                    player_icons[i].UpdateWinningPlayer(false);
                }
            }
        }
    }
}
