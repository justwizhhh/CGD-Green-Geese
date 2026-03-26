using UnityEngine;

public class MainMenuResetter : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(this);
    }
}
