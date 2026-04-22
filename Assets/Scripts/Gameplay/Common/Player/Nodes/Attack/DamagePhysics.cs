using System.Collections;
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
                // Only deal damage if the object's speed is higher than that of the target player
                Rigidbody player_rb = collision.gameObject.GetComponentInParent<Rigidbody>();
                if (player_rb != null)
                {
                    if (velocity >= player_rb.linearVelocity.magnitude)
                    {
                        CheckCollision(collision);
                    }
                }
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

        if (flattenNormalY)
        {
            contactPosition.y = collision.transform.position.y;
            normal.y = 0;
        }

        // Move the player out of the collision to prevent overlaps
        collision.rigidbody.position -= normal * maxOverlapDistance;

        // if the player's collider is only skimming the other collider, still apply a minimum force to push them away
        if (Vector3.Distance(contactPoint.otherCollider.transform.position, contactPosition) > skimCollisionMinDistance)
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
    }
}
