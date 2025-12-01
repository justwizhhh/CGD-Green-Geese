using UnityEngine;

public class DamagePhysics : MonoBehaviour, ITeamReciever
{
    private Owner team_owner;

    [Header("Damage Params")]

    [SerializeField] private bool allow_damage_while_stationary = true;

    [SerializeField] private float impact_velocity_threshold;

    [Range(0,1)]
    [SerializeField] private float damage_velocity = 3;

    [Space]
    [Header("Audio")]
    [SerializeField] FMODUnity.EventReference BallSound;

    public Owner _Owner { get => team_owner; set => team_owner = value; }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.sqrMagnitude > impact_velocity_threshold) 
        {
            CheckCollision(collision);
        }
    }

    private void CheckCollision(Collision collision)
    {
        //Find all IAttackRecievers above the collider (in the heirarchy)
        IAttackReciever[] recievers = collision.collider.GetComponentsInParent<IAttackReciever>();

        if (recievers.Length == 0)
            return; // no point calculating damage if there is nothing to damage

        if (!allow_damage_while_stationary && GetComponent<Rigidbody>().linearVelocity.sqrMagnitude < 8)
            return;


        ContactPoint contactPoint = collision.GetContact(0);
        Vector3 contactPosition = contactPoint.point;
        Vector3 normal = contactPoint.normal;

        // Unneeded complicated calculations woops got carried away!
        float velocityAtFace = Vector3.Scale(normal, collision.relativeVelocity).sqrMagnitude;
        float damage = velocityAtFace * damage_velocity;

        Attack attack = new Attack
        {
            damage = damage,
            direction = normal,
            owner = team_owner,
            position = contactPosition,
            soundPath = BallSound.Guid
        };

        foreach (IAttackReciever reciever in recievers) 
        {
            reciever.TakeDamage(attack);
            reciever.TakeKnockback(attack);
        }
    }
}
