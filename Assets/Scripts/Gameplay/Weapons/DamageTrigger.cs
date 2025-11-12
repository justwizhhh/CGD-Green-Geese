using UnityEngine;

public class DamageTrigger : MonoBehaviour, ITeamReciever
{
    public Owner _Owner { get => currentTeam; set => currentTeam = value; }

    [SerializeField] private float damage;

    private Owner currentTeam;

    private void OnTriggerEnter(Collider other)
    {
        IAttackReciever attackReciever = other.GetComponentInParent<IAttackReciever>();

        if (attackReciever != null)
        {
            Vector3 direction = (other.transform.position - transform.position).normalized;
            Attack attack = new Attack
            {
                damage = damage,
                direction = direction,
                position = other.transform.position,
                reaction = ReactionType.Knockback,
                owner = _Owner
            };
            attackReciever.TakeDamage(attack);
        }
    }
}
