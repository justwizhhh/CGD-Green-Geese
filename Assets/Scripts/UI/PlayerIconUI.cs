using System.Collections;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerIconUI : MonoBehaviour
{
    public float VerticalOffset;

    private PlayerController assigned_player;
    private CinemachineBrain assigned_camera;
    private TMP_Text text;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    public void AssignPlayer(int player_id, CinemachineCamera new_cam)
    {
        assigned_player = FindObjectsByType<PlayerController>(FindObjectsSortMode.None).ToList().
            Find(x => x.user.input.user.index == player_id - 1);

        text.text = "P" + player_id.ToString();
    }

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
