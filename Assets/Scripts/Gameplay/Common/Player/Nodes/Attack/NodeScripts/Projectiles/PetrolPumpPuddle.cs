using UnityEngine;

public class PetrolPumpPuddle : PaintPuddle
{
    [Space(10)]
    public BasePlayerState SlipperyEffectPrefab;
    public float SlipperyEffectTime;

    private void OnTriggerStay(Collider other)
    {
        PlayerController player;
        other.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            player.AssignPlayerState(SlipperyEffectPrefab, SlipperyEffectTime, 0);
        }
    }
}
