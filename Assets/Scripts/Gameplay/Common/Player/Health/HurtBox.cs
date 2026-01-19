using UnityEngine;

[RequireComponent(typeof(Collider))]
public class HurtBox : MonoBehaviour, IAttackReciever
{
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.4f);
        ScrapMetalEditor.EditorDrawGizmoStatics.DrawColliderShaded(GetComponent<Collider>());
    }

    public void TakeDamage(Attack attack)
    {
        if (enabled)
        {
            PlayerHealth health = GetComponentInParent<PlayerHealth>();
            if (health != null)
                health.TakeDamage(attack);
        }
    }

    public void TakeKnockback(Attack attack, bool is_damage_dependent = true)
    {
        if (enabled)
        {
            PlayerHealth health = GetComponentInParent<PlayerHealth>();
            if (health != null)
                health.TakeKnockback(attack, is_damage_dependent);
        }
    }
}
