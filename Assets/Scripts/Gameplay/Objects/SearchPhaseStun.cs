using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SearchPhaseStun : MonoBehaviour
{
    // -----------------------------
    //
    // Listens to player damage events and temporarily stuns attacking players in the search phase
    //
    // -----------------------------

    public BasePlayerState StunEffectPrefab;
    public float StunEffectDuration;

    private List<PlayerHealth> players = new List<PlayerHealth>();
    private List<PlayerController> player_controllers = new List<PlayerController>();

    private void Start()
    {
        players = FindObjectsByType<PlayerHealth>(FindObjectsSortMode.InstanceID).ToList();

        foreach (var player in players)
        {
            player_controllers.Add(player.GetComponent<PlayerController>());
            player.m_PlayerAttacked.AddListener(ApplyStunEffect);
        }
    }

    private void OnDisable()
    {
        foreach (var player in players)
        {
            player.m_PlayerAttacked.RemoveListener(ApplyStunEffect);
        }
    }

    private void ApplyStunEffect(Owner attacking_owner)
    {
        Debug.Log(attacking_owner);
        PlayerController attacking_player = player_controllers.Find(x => x._owner == attacking_owner);

        if (attacking_player != null)
        {
            attacking_player.AssignPlayerState(StunEffectPrefab, StunEffectDuration, 0);
        }
    }
}
