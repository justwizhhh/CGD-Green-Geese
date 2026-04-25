using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class DamageTrigger : MonoBehaviour, ITeamReciever
{
    [HideInInspector]
    public bool IsDirectionalKnockback;

    [HideInInspector, Range(0, 90)]
    public float DirectionalKnockback;

    private Vector3 direction;

    [HideInInspector]
    public GameObject owningPlayer;

    //when the trigger is likely to be activated while the player is in the trigger, for example the popcorn gun
    public bool OnStay = false;
    public bool Parryable = true;
    public bool canAttack = false;
    public bool CheckWholeBody = false;

    [HideInInspector] public UnityEvent HitCollisionEvent = new UnityEvent();

    //do once bool so the popcorn gun only goes off once if using onStay
    //please make true before doing attack, and made true after cool down in the node scripts
    [HideInInspector]
    public bool doOnce = true;

    public Owner _Owner { get => currentTeam; set => currentTeam = value; }

    [Space(10)]
    public float hitMinDistance = 0;
    public float hitMaxDistance = 0;

    [Space(10)]
    public float damage;
    public float minDamage = 0;
    public float knockback;
    public float minKnockback = 0;

    [Space(10)]
    public BasePlayerState appliedStatusEffect;
    public float statusEffectTime;
    public float statusEffectStackTime;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference impactEvent;


    private BasePlayerAttackNode _AttackNode;
    private Collider thisCollider; // for Editor stuff
    private Owner currentTeam;

    private void Awake()
    {
        _AttackNode = GetComponentInParent<BasePlayerAttackNode>(true);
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
            //Call Attack function, because using do once, disable attack is true
            AttackFunction(other, true);
        }
        //In the weapon after the cool downs doOnce should be reset to True
        //PLEASE DONT FORGET THIS
    }

    private void AttackFunction(Collider other, bool disableAttack)
    {
        IAttackReciever attackReciever = null;
        if (CheckWholeBody)
            other.GetComponentInParent<IAttackReciever>();
        else
            other.GetComponent<IAttackReciever>();

        if (attackReciever != null && canAttack)
        {
            if (IsDirectionalKnockback)
            {
                direction = (other.transform.position - owningPlayer.transform.position).normalized;

                Vector3 horizontalDirection = new Vector3(direction.x, 0, direction.z).normalized;

                float verticalComp = Mathf.Sin(DirectionalKnockback * Mathf.Deg2Rad);
                float horizontalComp = Mathf.Cos(DirectionalKnockback * Mathf.Deg2Rad);

                Vector3 knockbackDirection = ((horizontalDirection * horizontalComp) + (Vector3.up * verticalComp)).normalized;
                direction = knockbackDirection;
            }
            else
            {
                direction = (other.transform.position - transform.position).normalized;
            }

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
                soundPath = impactEvent.Guid,
                node = _AttackNode
            };
            attackReciever.TakeDamage(attack);
            attackReciever.TakeKnockback(attack, false);

            // Apply status effect on opponent player if any has been assigned
            if (appliedStatusEffect != null)
            {
                other.GetComponentInParent<PlayerController>().AssignPlayerState(
                    appliedStatusEffect,
                    statusEffectTime,
                    statusEffectStackTime);
            }

            if (disableAttack)
            {
                doOnce = false;
            }

            HitCollisionEvent.Invoke();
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
