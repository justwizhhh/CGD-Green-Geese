using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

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
    private Image arrow_image;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        arrow_image = GetComponentInChildren<Image>();
    }

    // Give the UI icon a PlayerController object position to follow
    public void AssignPlayer(Owner player_id, CinemachineCamera new_cam, GameplayController controller)
    {
        assigned_player = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).ToList().
            Find(x => x._owner == player_id);

        switch (player_id)
        {
            case Owner.Player1:
                text.text = "P1";
                text.color = controller.Player1RingColour;
                arrow_image.color = controller.Player1RingColour;
                break;

            case Owner.Player2:
                text.text = "P2";
                text.color = controller.Player2RingColour;
                arrow_image.color = controller.Player2RingColour;
                break;

            case Owner.CPU:
                text.text = "CPU";
                text.color = controller.DefaultPlayerRingColour;
                arrow_image.color = controller.DefaultPlayerRingColour;
                break;

            case Owner.None:
                text.text = "ERROR";
                text.color = controller.DefaultPlayerRingColour;
                arrow_image.color = controller.DefaultPlayerRingColour;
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
