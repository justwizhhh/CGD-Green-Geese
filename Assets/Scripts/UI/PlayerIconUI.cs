using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerIconUI : MonoBehaviour
{
    // -----------------------------
    //
    // This UI icon hovers over a player's head and tells them which player they are (P1, P2, etc.)
    //
    // -----------------------------

    public float VerticalOffset;

    private string player_text_cache;

    private PlayerController assigned_player;
    private CinemachineBrain assigned_camera;
    private TMP_Text text;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    // Give the UI icon a PlayerController object position to follow
    public void AssignPlayer(Owner player_id, CinemachineCamera new_cam)
    {
        assigned_player = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).ToList().
            Find(x => x._owner == player_id);

        switch (player_id)
        {
            case Owner.Player1:
                text.text = "Player 1";
                break;

            case Owner.Player2:
                text.text = "Player 2";
                break;

            case Owner.CPU:
                text.text = "CPU Player";
                break;

            case Owner.None:
                text.text = "Error";
                break;
        }
        
        player_text_cache = text.text;
    }

    // Change which camera will the UI icon be displayed on
    public void AssignCamera(CinemachineBrain camera)
    {
        assigned_camera = camera;
    }

    public void UpdateWinningPlayer(bool is_winning)
    {
        if (is_winning)
        {
            // TO-DO: replace with something fancier, maybe crown UI image gets enabled/disabled?
            text.text = player_text_cache + " is winning!";
        }
        else
        {
            text.text = player_text_cache;
        }
    }

    public void Update()
    {
        if (assigned_camera != null)
        {
            transform.position = assigned_camera.OutputCamera.WorldToScreenPoint(
                        assigned_player.rb.position) + new Vector3(0, VerticalOffset, 0);
        }
    }
}
