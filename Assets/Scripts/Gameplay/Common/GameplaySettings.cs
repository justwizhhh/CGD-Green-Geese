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

    public static GameplaySettings instance { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TogglePlayerKnockback(TMP_Text button_text)
    {
        CanPlayerTakeKnockback = !CanPlayerTakeKnockback;
        button_text.text = CanPlayerTakeKnockback ? "Player Knockback - On" : "Player Knockback - Off";
    }
}
