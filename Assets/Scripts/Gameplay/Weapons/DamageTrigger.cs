using System.Data.Common;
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
            Attack attack = new Attack 
            {
                damage = damage, 
                direction = transform.transform.forward,
                position = other.transform.position,
                reaction = ReactionType.Knockback,
                owner = _Owner
            };
            attackReciever.TakeDamage(attack);
        }
    }
}
