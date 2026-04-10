using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugKey : MonoBehaviour
{
    [SerializeField] private KeyCode restartGame;
    [SerializeField] private KeyCode startFight;
    [SerializeField] private KeyCode startSearch;
    [SerializeField] private KeyCode loadResultsScreen;
    [SerializeField] private KeyCode toggleFullScreen;

    private void Awake()
    {
        if (FindObjectsByType<DebugKey>(FindObjectsSortMode.None).Length == 1)
        {
            DontDestroyOnLoad(gameObject);
        }
        else
            this.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        var controller = GameplayController.instance;
        
        if (Input.GetKeyDown(restartGame))
        {
            SceneManager.LoadScene(0);
        }
        else if (Input.GetKeyDown(startFight))
        {
            if (controller != null)
            {
                controller.m_SearchPhaseEnded.Invoke();
                controller.Destroy_IntroTransition();
            }  
        }
        else if (Input.GetKeyDown(startSearch))
        {
            if (controller != null)
            {
                controller.ForceCompleteRound();
                controller.Search_IntroTransition();
            }
        }
        else if (Input.GetKeyDown(loadResultsScreen))
        {
            if (controller != null)
            {
                controller.ForceCompleteGame();
                controller.Results_IntroTransition();
            }
        }
        else if (Input.GetKeyDown(toggleFullScreen))
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
    }
}
