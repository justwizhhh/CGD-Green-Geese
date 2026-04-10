using UnityEngine;

public class DamagePhysics : MonoBehaviour, ITeamReciever
{
    private Owner team_owner;

    [Header("Damage Params")]
    [SerializeField] private float damage;
    [SerializeField] private float knockback;
    [SerializeField] private float minimumDamageVelocity;
    [SerializeField] private float maximumVelocity;

    [Space]
    [Header("Audio")]
    [SerializeField] FMODUnity.EventReference BallSound;

    public Owner _Owner { get => team_owner; set => team_owner = value; }

    private BasePlayerAttackNode _AttackNode;

    private void Awake()
    {
        _AttackNode = GetComponentInParent<BasePlayerAttackNode>(true);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // For some reason, stationary circus balls have unusually high velocities, so 'maximumVelocity' will hopefully catch that and stop dealing damage when not moving
        float velocity = GetComponent<Rigidbody>().linearVelocity.magnitude;
        if (velocity >= minimumDamageVelocity && velocity < maximumVelocity)
        {
            if ((collision.gameObject.CompareTag("Player") && collision.body && collision.body.GetComponentInParent<HurtBox>())
                && team_owner == Owner.None)
            {
                CheckCollision(collision);
            }
        }
    }

    private void CheckCollision(Collision collision)
    {
        //Find all IAttackRecievers above the collider (in the hierarchy)
        IAttackReciever[] recievers = collision.collider.GetComponentsInParent<IAttackReciever>();

        if (recievers.Length == 0)
            return; // no point calculating damage if there is nothing to damage

        ContactPoint contactPoint = collision.GetContact(0);
        Vector3 contactPosition = contactPoint.point;
        Vector3 normal = contactPoint.normal;

        Attack attack = new Attack
        {
            damage = damage,
            knockback = knockback,
            direction = normal,
            owner = team_owner,
            position = contactPosition,
            soundPath = BallSound.Guid,
            node = _AttackNode
        };

        foreach (IAttackReciever reciever in recievers) 
        {
            reciever.TakeDamage(attack);
            if (knockback != 0)
                reciever.TakeKnockback(attack);
        }
    }
}
