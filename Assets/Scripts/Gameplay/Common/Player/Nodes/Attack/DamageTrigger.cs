using System.Runtime.CompilerServices;
using UnityEngine;


[RequireComponent(typeof(Collider))]
public class DamageTrigger : MonoBehaviour, ITeamReciever
{
    public bool canAttack = false;
    public Owner _Owner { get => currentTeam; set => currentTeam = value; }

    public float damage;
    public float knockback;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference impactEvent;

    //do once bool so the popcorn gun only goes off once if using onStay
    public bool doOnce = true;

    //when the trigger is likely to be activated while the player is in the trigger, for example the popcorn gun
    public bool OnStay = false;

    private Collider thisCollider; // for Editor stuff
    private Owner currentTeam;

    private void Awake()
    {
        canAttack = false;

        FindTriggerCollider();
    }

    private void FindTriggerCollider() 
    {
        Collider[] cols = GetComponents<Collider>();
        for (int i = 0; i < cols.Length; i++)
        {
            if (cols[i].isTrigger)
            {
                thisCollider = cols[i];
                break;
            }
        }
    }

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }


    private void OnTriggerEnter(Collider other)
    {
        //if not using OnStay
        if (!OnStay)
        {
            //call attack function like normal
            AttackFunction(other, false);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        //if using OnStay and doOnce is ready
        if (OnStay && doOnce && canAttack)
        {
            //Call Attack function
            AttackFunction(other, true);
        }
        //In the weapon after the cool downs doOnce should be reset to True
        //PLEASE DONT FORGET THIS
    }

    private void AttackFunction(Collider other, bool disableAttack)
    {
        IAttackReciever attackReciever = other.GetComponent<IAttackReciever>();

        if (attackReciever != null && canAttack)
        {
            //Debug.Log("PLAYER GETTING OUCHIED");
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

            if (disableAttack)
            {
                doOnce = false;
            }
        }
    }

#if UNITY_EDITOR

    private void OnDrawGizmos()
    {
        if (canAttack == true) 
        {
            if (thisCollider == null)
                FindTriggerCollider();
            if (thisCollider == null) // if STILL null
            {
                Debug.Log($"{gameObject.name} - Remember to add a collider with IsTrigger set to true!");
                return;
            }
            Gizmos.color = Color.red;
            ScrapMetalEditor.EditorDrawGizmoStatics.DrawColliderShaded(thisCollider);
        }
    }

#endif
}
