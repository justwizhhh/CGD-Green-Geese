using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

public class SuddenDeathManager : MonoBehaviour
{
    public Transform ArenaCentre;
    public CinemachineCamera ZoomedInCamera;

    [Space(10)]
    [Header("Bomb Settings")]
    public SuddenDeathBomb BombPrefab;
    public int BombPoolCount;
    public float BombSpawnRadius;
    public float BombMinSpawnTime;
    public float BombMaxSpawnTime;
    public float BombForce;
    public float BombVerticalDistance;
    public float BombRandomPosOffset;
    
    private List<SuddenDeathBomb> pooled_bomb_list = new List<SuddenDeathBomb>();

    private DestroyLevelInfo destroy_info;
    
    private void Awake()
    {
        destroy_info = FindFirstObjectByType<DestroyLevelInfo>();

        for (int i = 0; i < BombPoolCount; i++)
        {
            SuddenDeathBomb new_bomb = Instantiate(BombPrefab);
            new_bomb.gameObject.SetActive(false);
            pooled_bomb_list.Add(new_bomb);
        }
    }

    private void OnEnable()
    {
        GameplayController.instance.m_DestroyPhaseSuddenDeath.AddListener(Activate);
    }

    private void OnDisable()
    {
        GameplayController.instance.m_DestroyPhaseSuddenDeath.RemoveListener(Activate);
    }

    private void OnDrawGizmosSelected()
    {
        Handles.color = Color.yellow;
        Handles.DrawWireDisc(transform.position, transform.up, BombSpawnRadius);
    }

    [ContextMenu("Activate")]
    public void Activate()
    {
        ZoomedInCamera.gameObject.SetActive(true);
        StartCoroutine(BombSpawnTimer());
    }

    private IEnumerator BombSpawnTimer()
    {
        while (enabled)
        {
            foreach (SuddenDeathBomb bomb in pooled_bomb_list)
            {
                if (!bomb.gameObject.activeSelf)
                {
                    Vector2 random_pos = Random.insideUnitCircle.normalized * BombSpawnRadius;
                    bomb.transform.position = new Vector3(random_pos.x, transform.position.y, random_pos.y);

                    bomb.gameObject.SetActive(true);
                    bomb.Rb.linearVelocity = Vector3.zero;

                    Vector3 target_pos = ArenaCentre.position
                        + new Vector3(
                            Random.Range(-BombRandomPosOffset, BombRandomPosOffset),
                            BombVerticalDistance,
                            Random.Range(-BombRandomPosOffset, BombRandomPosOffset));
                    bomb.transform.LookAt(target_pos, Vector3.up);

                    bomb.ActivateBomb();
                    bomb.Rb.AddForce(bomb.transform.forward * BombForce, ForceMode.Impulse);

                    break;
                }
            }

            yield return new WaitForSeconds(Random.Range(BombMinSpawnTime, BombMaxSpawnTime));
        }
    }
}
