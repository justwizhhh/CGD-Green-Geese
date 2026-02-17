public interface IAttackReciever
{
    public void TakeDamage(Attack attack);
    public void TakeKnockback(Attack attack, bool is_damage_dependent = true);
}

public enum Owner
{
    None,
    Player1,
    Player2,
    CPU
}

public enum ReactionType
{
    Invincibility,
    Knockback,
    None
}


public struct Attack
{
    public float damage;
    public float knockback;
    public Owner owner;
    public BasePlayerAttackNode node;
    public ReactionType reaction;
    public UnityEngine.Vector3 direction;
    public UnityEngine.Vector3 position;
    public FMOD.GUID soundPath;
}
