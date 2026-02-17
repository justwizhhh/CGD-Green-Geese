using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SuddenDeathManager : MonoBehaviour
{
    // -----------------------------
    //
    // This class is used to enable Sudden Death mode (at the end of a Destroy phase) and manipulate the scene during Sudden Death mode
    //
    // -----------------------------

    public Transform ArenaCentre;
    public CinemachineCamera ZoomedInCamera;

    [Space(10)]
    [Header("Bomb Spawner Settings")]
    public SuddenDeathBomb BombPrefab;
    public int BombPoolCount;
    public float BombSpawnRadius;
    public float BombMinSpawnTime;
    public float BombMaxSpawnTime;
    public float BombForce;
    public float BombVerticalDistance;
    public float BombRandomPosOffset;

    [Space(10)]
    [Header("Flash Settings")]
    public Volume Volume;
    public Color FlashColor;
    public float FlashSinLength;
    public float FlashSinAmplitude;

    private ColorAdjustments color_adjustments;

    private bool is_active;
    private float flash_timer;
    private List<SuddenDeathBomb> pooled_bomb_list = new List<SuddenDeathBomb>();

    private GameplayController gameplay;

    private void Awake()
    {
        for (int i = 0; i < BombPoolCount; i++)
        {
            SuddenDeathBomb new_bomb = Instantiate(BombPrefab);
            new_bomb.gameObject.SetActive(false);
            pooled_bomb_list.Add(new_bomb);
        }
    }

    private IEnumerator Start()
    {
        while (GameplayController.instance == null)
            yield return null;

        gameplay = GameplayController.instance;

        if (gameplay != null)
        {
            gameplay.m_DestroyPhaseSuddenDeath.AddListener(Activate);
        }

        Volume.profile.TryGet<ColorAdjustments>(out color_adjustments);
    }

    private void OnDisable()
    {
        if (gameplay != null)
        {
            gameplay.m_DestroyPhaseSuddenDeath.RemoveListener(Activate);
        }
    }

    [ContextMenu("Activate")]
    public void Activate()
    {
        ZoomedInCamera.gameObject.SetActive(true);
        StartCoroutine(BombSpawnTimer());
        is_active = true;
    }

    private IEnumerator BombSpawnTimer()
    {
        while (enabled)
        {
            foreach (SuddenDeathBomb bomb in pooled_bomb_list)
            {
                // Find a pooled bomb object that isn't being used, position it along a random point on a circle
                // around the arena, and throw it into the arena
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

    private void Update()
    {
        if (is_active)
        {
            flash_timer += Time.deltaTime;

            color_adjustments.colorFilter.value = Color.Lerp(Color.white, FlashColor,
                ((Mathf.Sin(flash_timer * FlashSinLength) * FlashSinAmplitude) + 1) / 2);
        }
    }

#if UNITY_EDITOR
    // Previews the circle area that bombs will be randomly spawned from
    private void OnDrawGizmosSelected()
    {
        Handles.color = Color.yellow;
        Handles.DrawWireDisc(transform.position, transform.up, BombSpawnRadius);
    }
#endif
}
