using UnityEngine;

public class KnockbackTrigger : MonoBehaviour
{
    public bool canKnockback = false;
    public Owner _Owner { get => currentTeam; set => currentTeam = value; }
    [SerializeField] private float knockback;

    [Space]
    [Header("Audio")]
    [SerializeField] private FMODUnity.EventReference impactEvent;

    private Owner currentTeam;

    private void OnTriggerEnter(Collider other)
    {
        IAttackReciever attackReciever = other.GetComponent<IAttackReciever>();

        if (attackReciever != null && canKnockback)
        {
            Vector3 direction = (other.transform.position - transform.position).normalized;
            Attack attack = new Attack
            {
                knockback = knockback,
                direction = direction,
                position = other.transform.position,
                reaction = ReactionType.Knockback,
                owner = _Owner,
                soundPath = impactEvent.Guid
            };
            attackReciever.TakeKnockback(attack);
            Debug.Log("Knockback successfully applied");
        }
    }
}
