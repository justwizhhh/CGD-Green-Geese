using System.Runtime.CompilerServices;
using UnityEngine;

public class DamageTrigger : MonoBehaviour, ITeamReciever
{
    public bool canAttack = false;
    public Owner _Owner { get => currentTeam; set => currentTeam = value; }
    [SerializeField] private float damage;
    [SerializeField] private float knockback;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference impactEvent;

    //do once bool so the popcorn gun only goes off once if using onStay
    public bool doOnce = true;

    //when the trigger is likely to be activated while the player is in the trigger, for example the popcorn gun
    public bool OnStay = false;

    private Owner currentTeam;

    private void OnTriggerEnter(Collider other)
    {
        //if not using OnStay
        if (!OnStay)
        {
            //call attack function like normal
            AttackFunction(other);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        //if using OnStay and doOnce is ready
        if (OnStay && doOnce && canAttack)
        {
            //Call Attack function
            AttackFunction(other);
            //disable do once
            doOnce = false;
        }
        //In the weapon after the cool downs doOnce should be reset to True
        //PLEASE DONT FORGET THIS
    }

    private void AttackFunction(Collider other)
    {
        IAttackReciever attackReciever = other.GetComponentInParent<IAttackReciever>();

        if (attackReciever != null && canAttack)
        {
            Debug.Log("PLAYER GETTING OUCHIED");
            Vector3 direction = (other.transform.position - transform.position).normalized;
            Attack attack = new Attack
            {
                damage = damage,
                knockback = knockback,
                direction = direction,
                position = other.transform.position,
                reaction = ReactionType.Knockback,
                owner = _Owner,
                soundPath = impactEvent.Guid
            };
            attackReciever.TakeDamage(attack);
            attackReciever.TakeKnockback(attack, false);
        }
    }
}
