using UnityEngine;

public class PetrolPumpPuddle : PaintPuddle
{
    [Space(10)]
    public BasePlayerState SlipperyEffectPrefab;
    public float SlipperyEffectTime;
    public FMODUnity.EventReference F_PlayerCollisionSound;

    private void OnTriggerStay(Collider other)
    {
        PlayerController player;
        other.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            player.AssignPlayerState(SlipperyEffectPrefab, SlipperyEffectTime, 0);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player;
        other.gameObject.TryGetComponent(out player);
        if (player != null)
        {
            FMODUnity.RuntimeManager.PlayOneShot(F_PlayerCollisionSound);
        }
    }
}
