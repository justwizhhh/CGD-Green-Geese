public interface IAttackReciever
{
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
        public Owner owner;
        public ReactionType reaction;
        public UnityEngine.Vector3 direction;
        public UnityEngine.Vector3 position;
    }
    public void TakeDamage(Attack attack);
}
