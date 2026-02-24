using UnityEngine;

public class KnockbackResistanceAnimTrigger : MonoBehaviour
{
    private PlayerHealth player;
    private MovementAction_KnockbackResistance action;
    private Animator anim;

    private void OnEnable()
    {
        action = GetComponentInParent<MovementAction_KnockbackResistance>();
        anim = GetComponentInParent<Animator>();

        player = action.GetComponentInParent<PlayerHealth>();

        if (player != null)
            player.m_PlayerAttacked.AddListener(PlayHitAnim);
    }

    private void OnDisable()
    {
        if (player != null)
            player.m_PlayerAttacked.RemoveListener(PlayHitAnim);
    }

    private void PlayHitAnim(Owner owner)
    {
        anim.SetTrigger("Hit");
    }
}
