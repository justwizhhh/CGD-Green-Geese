using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameplaySettings : MonoBehaviour
{
    // -----------------------------
    //
    // Global options variables for toggling gameplay
    //
    // -----------------------------

    public bool CanPlayerTakeKnockback;

    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void TogglePlayerKnockback(TMP_Text button_text)
    {
        CanPlayerTakeKnockback = !CanPlayerTakeKnockback;
        button_text.text = CanPlayerTakeKnockback ? "Player Knockback - On" : "Player Knockback - Off";
    }
}
