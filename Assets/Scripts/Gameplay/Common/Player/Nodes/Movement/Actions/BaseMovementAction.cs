using System.Collections;
using UnityEngine;

public class BaseMovementAction : MonoBehaviour
{
    // ------------------------------------
    //
    // Base class for all player movement action components.
    // Functions in these components get called by the 'ActionEventStart' and 'ActionEventEnd' events in 'BasePlayerMovementNode'.
    //
    // ------------------------------------

    public float ChargeMaxTime;

    protected bool is_holding_input;
    protected float input_time;

    protected bool is_on_cooldown;

    protected PlayerController player;
    protected BasePlayerMovementNode movement_node;

    // This function gets called by the Movement Node's "ActionEventAwake" event, to make sure the action gets reset on scene reload 
    public virtual void SetUp()
    {
        GetPlayerRefs();

        is_holding_input = false;
        input_time = 0;
    }

    protected void GetPlayerRefs()
    {
        player = GetComponentInParent<PlayerController>();

        movement_node = GetComponent<BasePlayerMovementNode>();
        if (movement_node == null)
            movement_node = GetComponentInParent<BasePlayerMovementNode>();
    }

    protected IEnumerator CooldownTimer()
    {
        is_on_cooldown = true;
        movement_node.cooldownStartTime = Time.timeSinceLevelLoad;
        yield return new WaitForSeconds(movement_node.ActionCooldownTime);
        is_on_cooldown = false;
        movement_node.PlayRechargeAnimation();
    }
}
