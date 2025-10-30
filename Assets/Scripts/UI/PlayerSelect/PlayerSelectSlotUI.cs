using TMPro;
using UnityEngine;

public class PlayerSelectSlotUI : MonoBehaviour
{
    public LocalUser AssignedUser;

    private TMP_Text text;

    private void Awake()
    {
        text = GetComponentInChildren<TMP_Text>();
    }

    private void Update()
    {
        if (AssignedUser != null)
        {
            text.text = "Player " + (AssignedUser.input.user.index + 1) + " has connected!";
        }
        else
        {
            text.text = "Press any button to connect.";
        }
    }
}
