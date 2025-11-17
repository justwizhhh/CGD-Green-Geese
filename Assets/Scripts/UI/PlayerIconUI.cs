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

    private PlayerController assigned_player;
    private CinemachineBrain assigned_camera;
    private TMP_Text text;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    // Give the UI icon a PlayerController object position to follow
    public void AssignPlayer(int player_id, CinemachineCamera new_cam)
    {
        assigned_player = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).ToList().
            Find(x => x.user.input.user.index == player_id - 1);

        text.text = "P" + player_id.ToString();
    }

    // Change which camera will the UI icon be displayed on
    public void AssignCamera(CinemachineBrain camera)
    {
        assigned_camera = camera;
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
