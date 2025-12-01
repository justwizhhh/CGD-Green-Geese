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


    private Owner currentTeam;

    private void OnTriggerEnter(Collider other)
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
