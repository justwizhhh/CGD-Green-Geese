using UnityEngine;

public class MainMenuResetter : MonoBehaviour
{
    public static MainMenuResetter instance { get; private set; }
    
    private void OnEnable()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
