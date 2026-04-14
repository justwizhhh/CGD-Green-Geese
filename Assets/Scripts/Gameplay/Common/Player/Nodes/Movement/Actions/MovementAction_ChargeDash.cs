using System.Collections;
using UnityEngine;

public class MovementAction_ChargeDash : BaseMovementAction
{
    // ------------------------------------
    //
    // Player Movement Action - charges up a dash boost move and applies an extended force on the player
    //
    // ------------------------------------

    public float ChargeMinTime;

    [Space(10)]
    public float CappedMaxSpeed;
    public float ChargeImpulseForce;
    public float ChargeMinForce;
    public float ChargeMaxForce;
    public float ChargeMinDuration;
    public float ChargeMaxDuration;

    [Space(10)]
    public Animation ChargeAnim;

    private bool is_charging;
    private float max_speed_cache;

    private float final_charge_force;
    private float final_charge_duration;

    protected Animator anim;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    public void StartCharge()
    {
        GetPlayerRefs();
        
        if (!is_holding_input && !is_on_cooldown 
            && player.user.GameplayInput_Movement != Vector2.zero && movement_node.IsGrounded)
        {
            anim.SetBool("Ability", true);
            max_speed_cache = movement_node.MaxMoveSpeed;
            movement_node.MaxMoveSpeed = CappedMaxSpeed;

            movement_node.charge_activated = true;
            movement_node.chargeStartTime = Time.timeSinceLevelLoad;

            ChargeAnim.gameObject.SetActive(true);
            ChargeAnim.Play();

            is_holding_input = true;

        }
    }

    public void EndCharge()
    {
        if (player != null && is_holding_input)
        {
            anim.SetBool("Ability", false);
            is_holding_input = false;
            movement_node.charge_activated = false;
            movement_node.MaxMoveSpeed = max_speed_cache;

            ChargeAnim.gameObject.SetActive(false);

            if (input_time >= ChargeMinTime)
            {
                float t = input_time / ChargeMaxTime;
                final_charge_force = Mathf.Lerp(ChargeMinForce, ChargeMaxForce, t);
                final_charge_duration = Mathf.Lerp(ChargeMinDuration, ChargeMaxDuration, t);

                player.rb.AddForce(player.transform.forward * ChargeImpulseForce, ForceMode.Impulse);
                movement_node.MaxMoveSpeed = max_speed_cache;

                StopAllCoroutines();
                StartCoroutine(ApplyCharge());
            }
            else
            {
                is_charging = false;
                input_time = 0;
            }
        }
    }

    private void Update()
    {
        if (is_holding_input)
        {
            if (input_time < ChargeMaxTime)
            {
                input_time += Time.deltaTime;
            }
        }
        
        if (is_charging && player != null)
        {
            player.rb.AddForce(transform.forward * final_charge_force, ForceMode.Acceleration);
        }
    }

    private IEnumerator ApplyCharge()
    {
        is_charging = true;
        yield return new WaitForSeconds(final_charge_duration);
        is_charging = false;
        input_time = 0;

        StartCoroutine(CooldownTimer());
    }

    private void OnEnable()
    {
        DetachNode();
    }

    private void OnDisable()
    {
       //Debug.Log("Mannequin Legs Detached");
        //EndCharge();
    }

    public void DetachNode()
    {
        is_holding_input = false;
        if (movement_node != null)
            movement_node.MaxMoveSpeed = max_speed_cache;
        is_charging = false;
        input_time = 0;

        is_on_cooldown = false;

        ChargeAnim.gameObject.SetActive(false);
    }
}
