using System.Collections;
using UnityEngine;

public class DestroyIntroMagnet : MonoBehaviour
{
    // -----------------------------
    //
    // Simple magnet prop that moves off-screen when the players get dropped into the fight arenas
    //
    // -----------------------------

    public float SpawnHeightOffset;

    [Space(10)]
    public float MoveDelay;
    public float MoveSpeed;
    public Vector3 MoveDirection;

    [Space(10)]
    public float DespawnDelay;

    private bool is_moving_out;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void AssignPlayer(PlayerController player)
    {
        transform.position = new Vector3(
            player.transform.position.x,
            player.transform.position.y + SpawnHeightOffset,
            player.transform.position.z);
        StartCoroutine(MoveOutTimer());
    }

    private IEnumerator MoveOutTimer()
    {
        is_moving_out = false;
        yield return new WaitForSeconds(MoveDelay);
        is_moving_out = true;
        StartCoroutine(DespawnTimer());
    }

    private void Update()
    {
        if (is_moving_out)
        {
            rb.position += MoveDirection * MoveSpeed * Time.deltaTime;
        }
    }

    private IEnumerator DespawnTimer()
    {
        yield return new WaitForSeconds(DespawnDelay);
        Destroy(gameObject);
    }
}
