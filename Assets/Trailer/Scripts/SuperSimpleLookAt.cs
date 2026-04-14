using UnityEngine;

public class SuperSimpleLookAt : MonoBehaviour
{
    [SerializeField]
    private GameObject LookAtActor;

    [SerializeField]
    private bool UseLookAt = false;

    // Update is called once per frame
    void Update()
    {
        if (UseLookAt && LookAtActor != null)
        {
            transform.LookAt(LookAtActor.transform.position);
        }
        else if (LookAtActor == null)
        {
            Debug.Log("WARNING ASSIGN LOOK AT ACTOR!!!!!!");
        }
    }
}
