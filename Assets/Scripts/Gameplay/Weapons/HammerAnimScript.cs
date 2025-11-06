using UnityEngine;

public class SimpleWeaponAnimation : MonoBehaviour
{

    private Animator attackAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackAnim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            attackAnim.SetTrigger("Attacking");
        }
    }
}
