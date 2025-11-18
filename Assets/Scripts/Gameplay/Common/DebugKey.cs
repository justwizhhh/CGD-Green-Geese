using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugKey : MonoBehaviour
{
    [SerializeField] private KeyCode restartGame;
    [SerializeField] private KeyCode restartScene;
    [SerializeField] private KeyCode startFight;
    [SerializeField] private KeyCode startSearch;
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
        else if (Input.GetKeyDown(restartScene))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (Input.GetKeyDown(startFight))
        {
            SceneManager.LoadScene(4); // 4 is fight in build index currently
        }
        else if (Input.GetKeyDown(startSearch))
        {
            SceneManager.LoadScene(3); // 3 is search in build index currently
        }
    }
}
