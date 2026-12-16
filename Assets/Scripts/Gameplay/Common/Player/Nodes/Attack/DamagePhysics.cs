using UnityEngine;

public class DamagePhysics : MonoBehaviour, ITeamReciever
{
    private Owner team_owner;

    [Header("Damage Params")]
    [SerializeField] private float damage;
    [SerializeField] private float knockback;
    [SerializeField] private float minimumDamageVelocity;
    [SerializeField] private float maximumVelocity;
    [SerializeField] private float maxOverlapDistance;

    [Space(10)]
    [SerializeField] private float skimCollisionMinDistance;
    [SerializeField] private float skimCollisionForce;

    [Space(10)]
    [SerializeField] private bool flattenNormalY;

    [Space(10)]
    [SerializeField] private float damageAnimTime;
    [SerializeField] private GameObject damageAnimation;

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
        if (enabled)
        {
            float velocity = GetComponent<Rigidbody>().linearVelocity.magnitude;
            if (velocity >= minimumDamageVelocity && velocity < maximumVelocity)
            {
                if ((collision.collider.gameObject.GetComponent<PlayerHealth>() 
                    || (collision.collider.gameObject.GetComponentInParent<PlayerHealth>())
                    && team_owner == Owner.None))
                {
                    Rigidbody player_rb = collision.collider.gameObject.GetComponentInParent<Rigidbody>();
                    if (player_rb != null)
                    {
                        CheckCollision(collision);
                    }
                }
            }
        }
    }

    private void CheckCollision(Collision collision)
    {
        // Find all IAttackRecievers above the collider (in the hierarchy)
        IAttackReciever[] recievers = collision.collider.GetComponentsInParent<IAttackReciever>();

        if (recievers.Length == 0)
            return; // No point calculating damage if there is nothing to damage

        ContactPoint contactPoint = collision.GetContact(0);
        Vector3 contactPosition = contactPoint.point;
        Vector3 normal = contactPoint.normal;

        if (flattenNormalY)
        {
            contactPosition.y = collision.transform.position.y;
            normal.y = 0;
        }

        // Move the player out of the collision to prevent overlaps
        collision.rigidbody.position -= normal * maxOverlapDistance;

        // If the player's collider is only skimming the other collider, still apply a minimum force to push them away
        if (Vector3.Distance(contactPoint.otherCollider.transform.position, contactPosition) 
            > skimCollisionMinDistance)
        {
            collision.rigidbody.AddForce(-normal * skimCollisionForce, ForceMode.Impulse);
        }

        // Deal damage/knockback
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

        if (recievers.Length > 0)
        {
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (damageAnimation != null)
            damageAnimation.SetActive(true);
    }

    private void OnDisable()
    {
        if (damageAnimation != null)
            damageAnimation.SetActive(false);
    }
}
