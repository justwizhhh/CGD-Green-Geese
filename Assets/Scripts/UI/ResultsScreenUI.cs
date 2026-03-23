using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsScreenUI : MonoBehaviour
{
    public float UserInputDelay;

    [Space(5)]
    [Header("UI Assets")]
    public TMP_Text WinningPlayerUI;
    public GameObject PressContinuePrompt;
    public List<GameObject> UIScreens = new List<GameObject>();

    [Space(5)]
    [Header("Scene Names")]
    public string PlayerSelectScene;
    public string TitlescreenScene;

    private int ui_state;
    private bool is_input_allowed = false;

    private List<LocalUser> user_inputs = new List<LocalUser>();

    private void Awake()
    {
        user_inputs = FindObjectsByType<LocalUser>(FindObjectsSortMode.InstanceID).ToList();
    }

    private void OnEnable()
    {
        StartCoroutine(DelayUserInput());
    }

    public void InitialiseUI(int winning_player)
    {
        for (int i = 0; i < UIScreens.Count; i++)
        {
            if (i == 0)
                UIScreens[i].gameObject.SetActive(true);
            else
                UIScreens[i].gameObject.SetActive(false);
        }
        
        WinningPlayerUI.gameObject.SetActive(true);
        PressContinuePrompt.SetActive(true);
        ui_state = 0;

        GameplayController gameplay = GameplayController.instance;
        if (winning_player == 0)
        {
            WinningPlayerUI.text = "No contest!";
        }
        else
        {
            WinningPlayerUI.text = "Player " + winning_player + " wins!";

            switch (winning_player)
            {
                case 1:
                    WinningPlayerUI.color = gameplay.Player1RingColour;
                    break;
                case 2:
                    WinningPlayerUI.color = gameplay.Player2RingColour;
                    break;
                default:
                    WinningPlayerUI.color = Color.white;
                    break;
            }
        }
    }

    private IEnumerator DelayUserInput()
    {
        is_input_allowed = false;
        yield return new WaitForSeconds(UserInputDelay);
        is_input_allowed = true;
    }

    private void UIifyPlayers()
    {
        GameplayController.instance.DisableAllPlayers(false);
        foreach (var user in user_inputs)
        {
            user.SwitchActionMap("UI");
        }
    }

    private void Update()
    {
        if (is_input_allowed)
        {
            foreach (var user in user_inputs)
            {
                if (user.GameplayInput_Pause)
                {
                    // Load the next UI screen
                    if (ui_state < UIScreens.Count - 1)
                    {
                        ui_state++;
                        for (int i = 0; i < UIScreens.Count; i++)
                        {
                            UIScreens[i].SetActive(i == ui_state);
                        }

                        if (ui_state > 0)
                        {
                            UIifyPlayers();
                        }
                        if (ui_state == UIScreens.Count - 1)
                        {
                            PressContinuePrompt.SetActive(false);
                        }

                        user.GameplayInput_Pause = false;
                        user.MenuInput_Submit = false;
                    }

                    StartCoroutine(DelayUserInput());
                    break;
                }
            }
        }
    }

    private void UnloadCurrentScene()
    {
        gameObject.SetActive(false);
        AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());

        enabled = false;
    }

    // UI button functions
    public void LoadRematch(bool full_reset)
    {
        // Un-UI-ify all players and give them control of their robot again
        foreach (var user in user_inputs)
        {
            Destroy(user.GetComponentInChildren<UIInputController>().gameObject);
            user.SwitchActionMap("Gameplay");
        }

        foreach (var ui in UIScreens)
        {
            ui.SetActive(false);
        }

        UnloadCurrentScene();
        if (full_reset)
        {
            GameplayController.instance.DeleteAllPlayers();
            GameplayController.instance.StartGame();
        }
        else
        {
            GameplayController.instance.ResetGame();
            GameplayController.instance.Search_IntroTransition();
        }
    }

    public void LoadPlayerSelect()
    {
        UnloadCurrentScene();
        SceneManager.LoadScene(PlayerSelectScene);
    }

    public void LoadTitlescreen()
    {
        UnloadCurrentScene();
        SceneManager.LoadScene(TitlescreenScene);
    }
}
