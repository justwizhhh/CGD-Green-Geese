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
        if (Input.GetKeyDown(restartGame))
        {
            SceneManager.LoadScene(0);
        }
        else if (Input.GetKeyDown(startFight))
        {
            if (GameplayController.instance != null)
                GameplayController.instance.Destroy_IntroTransition();
        }
        else if (Input.GetKeyDown(startSearch))
        {
            if (GameplayController.instance != null)
                GameplayController.instance.Search_IntroTransition();
        }
        else if (Input.GetKeyDown(loadResultsScreen))
        {
            if (GameplayController.instance != null)
                GameplayController.instance.Results_IntroTransition();
        }
    }
}
