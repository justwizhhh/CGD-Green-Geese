using UnityEngine;

public class SawNode :  BasePlayerAttackNode
{
    [SerializeField]
    Animator AttackAnim;

    bool Attacking = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Attacking && other.GetComponentInParent<IAttackReciever>() != null)
        {
            //Code for dealing damage
            Attack attack = new Attack
            {
                damage = 5,
                owner = Owner.Player1,
                position = other.transform.position,
                direction = other.transform.forward
            };
            other.GetComponentInParent<IAttackReciever>().TakeDamage(attack );
        }
    }

    public override void OnAttack(bool input)
    {
        //Add functionality for Weapon here
        AttackAnim.SetBool("Attack", input);
        Attacking = input;

    }
}
