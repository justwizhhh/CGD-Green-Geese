using UnityEngine;


[RequireComponent(typeof(Collider))]
public class DamageTrigger : MonoBehaviour, ITeamReciever
{
    public bool canAttack = false;
    public Owner _Owner { get => currentTeam; set => currentTeam = value; }

    [SerializeField] public float damage;

    [Space]
    [Header("Audio")]
    [SerializeField] public FMODUnity.EventReference impactEvent;

    private Collider thisCollider; // for Editor stuff
    private Owner currentTeam;

    private void Awake()
    {
        Collider[] cols = GetComponents<Collider>();
        canAttack = false;

        for(int i = 0; i < cols.Length; i++) 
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
        IAttackReciever attackReciever = other.GetComponentInParent<IAttackReciever>();

        if (attackReciever != null && canAttack)
        {
            Vector3 direction = (other.transform.position - transform.position).normalized;
            Attack attack = new Attack
            {
                damage = damage,
                direction = direction,
                position = other.transform.position,
                reaction = ReactionType.Knockback,
                owner = _Owner,
                soundPath = impactEvent.Guid
            };
            attackReciever.TakeDamage(attack);
            attackReciever.TakeKnockback(attack);
        }
    }

#if UNITY_EDITOR

    private void OnDrawGizmos()
    {
        if (canAttack == true) 
        {
            if (thisCollider == null)
                thisCollider = GetComponent<Collider>();
            Gizmos.color = Color.red;
            ScrapMetalEditor.EditorDrawGizmoStatics.DrawColliderShaded(thisCollider);
        }
    }

#endif
}
