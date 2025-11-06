using UnityEngine;

public class SawAnimScript : MonoBehaviour
{

    private Animator attackAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackAnim = GetComponent<Animator>();
        attackAnim.SetBool("Saw", true);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            attackAnim.SetTrigger("Swing");
        }
    }
}
