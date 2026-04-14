using UnityEngine;


public class SpotLightManager : MonoBehaviour
{
    [SerializeField] private Light[] spotlights;
    [SerializeField] private float lerpspeed;

    PlayerController[] players;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        players = GameplayController.instance.GetPlayers();
        if (players.Length == 0)
            this.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (spotlights.Length < i)
                break;

            Vector3 targetDirection = players[i].transform.position - spotlights[i].transform.position;

            // lerp?
            Vector3 lerpDirection =  Vector3.RotateTowards(spotlights[i].transform.forward, targetDirection, lerpspeed * Time.deltaTime, 0.0f);

            spotlights[i].transform.rotation = Quaternion.LookRotation(lerpDirection);
        }
    }
}
