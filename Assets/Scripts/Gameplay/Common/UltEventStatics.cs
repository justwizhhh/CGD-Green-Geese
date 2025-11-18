using UnityEngine;
using UnityEngine.SceneManagement;

public class UltEventStatics
{
    public static void MoveGameObjectToActiveScene(GameObject go)
    {
        SceneManager.MoveGameObjectToScene(go, SceneManager.GetActiveScene());
    }

    public static void DebugLog(string msg)
    {
        Debug.Log(msg);
    }
}
