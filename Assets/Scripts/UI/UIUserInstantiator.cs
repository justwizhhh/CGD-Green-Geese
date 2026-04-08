using UnityEngine;
using UnityEngine.InputSystem;

public class UIUserInstantiator : MonoBehaviour
{
    public int MaxPlayerCount;
    public GameObject UserPrefab;

    private void Awake()
    {
        if (UserPrefab == null && MaxPlayerCount != 0)
        {
            for (int i = 0; i < InputSystem.devices.Count; i++)
            {
                if (i < MaxPlayerCount)
                    Instantiate(UserPrefab);
            }
        }
    }
}
