using System.Runtime.CompilerServices;
using System.Xml.Xsl;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;


[RequireComponent(typeof(Collider))]
public class DamageTrigger : MonoBehaviour, ITeamReciever
{
    [HideInInspector]
    public bool isDirKnockback;

    [HideInInspector, Range(0, 90)]
    public int dirKnockback;

    //when the trigger is likely to be activated while the player is in the trigger, for example the popcorn gun
    public bool OnStay = false;

    public bool canAttack = false;
    public Owner _Owner { get => currentTeam; set => currentTeam = value; }

    [Space(10)]
    public float hitMinDistance = 0;
    public float hitMaxDistance = 0;

    [Space(10)]
    public float damage;
    public float minDamage = 0;
    public float knockback;
    public float minKnockback = 0;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference impactEvent;

    //do once bool so the popcorn gun only goes off once if using onStay
    public bool doOnce = true;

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
            AttackFunction(other, false);
        }
        //In the weapon after the cool downs doOnce should be reset to True
        //PLEASE DONT FORGET THIS
    }

    private void AttackFunction(Collider other, bool disableAttack)
    {
        IAttackReciever attackReciever = other.GetComponent<IAttackReciever>();

        if (attackReciever != null && canAttack)
        {
            Vector3 direction = (other.transform.position - transform.position).normalized;

            // If a minimum/maximum hit distance was specified, multiply damage and knockback to scale based
            // on how far away the opponent player is
            float final_damage = damage;
            float final_knockback = knockback;
            if (hitMinDistance != 0 && hitMaxDistance != 0)
            {
                float distance = Vector3.Distance(transform.position, other.transform.position);
                float percent = Mathf.InverseLerp(hitMaxDistance, hitMinDistance, distance);

                final_damage = Mathf.Lerp(minDamage, damage, percent);
                final_knockback = Mathf.Lerp(minKnockback, knockback, percent);
            }

            Attack attack = new Attack
            {
                damage = final_damage,
                knockback = final_knockback,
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

    private void OnDrawGizmosSelected()
    {
        if (hitMinDistance != 0 && hitMaxDistance != 0)
        {
            Gizmos.color = Color.yellow;
            Vector3 minStart = transform.position + (transform.right * 0.1f);
            Gizmos.DrawLine(minStart, minStart + (transform.forward * hitMinDistance));
            Gizmos.color = Color.blue;
            Vector3 maxStart = transform.position + (transform.right * -0.1f);
            Gizmos.DrawLine(maxStart, maxStart + (transform.forward * hitMaxDistance));
        }
    }

#endif
}
