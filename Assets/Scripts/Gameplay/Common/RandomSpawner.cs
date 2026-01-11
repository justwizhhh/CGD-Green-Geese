using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    public List<GameObject> Spawnables = new List<GameObject>();
    public float MinSpawnTime;
    public float MaxSpawnTime;

    [Space(10)]
    public int SpawnPooledObjectsCount;
    public int PooledObjectsDuplicates;
    public float DistanceFromPreviousSpawn;
    public float DistanceFromPlayer;

    [Space(10)]
    public GameObject bound1;
    public GameObject bound2;
    private Vector3 bound1Pos;
    private Vector3 bound2Pos;

    private Vector3 prev_spawn;
    private List<GameObject> pooled_spawnables = new List<GameObject>();

    private List<PlayerController> players = new List<PlayerController>();

    void Start()
    {
        //get position of the 2 bounds
        bound1Pos = bound1.transform.position;
        bound2Pos = bound2.transform.position;

        players = FindObjectsByType<PlayerController>(FindObjectsSortMode.InstanceID).ToList();
        GenerateSpawnablesPool();

        for (int i = 0; i < SpawnPooledObjectsCount; i++)
        {
            SpawnObject(GetRandomSpawn());
        }

        StartCoroutine(SpawningTimer());
    }

    private void GenerateSpawnablesPool()
    {
        // Create a pool of preinstantiated objects, along with optional duplicates for more randomised object variety
        for (int i = 0; i < PooledObjectsDuplicates; i++)
        {
            foreach (GameObject go in Spawnables)
            {
                GameObject new_object = Instantiate(go, Vector3.zero, Quaternion.identity);
                new_object.SetActive(false);
                pooled_spawnables.Add(new_object);
            }
        }
    }

    // Generate a random position in the map and cache it
    private Vector3 GetRandomSpawn()
    {
        Vector3 spawn_pos = prev_spawn;
        bool valid_spawn;

        // Only use a position that is far enough away from the previous one, to cover more area more efficiently
        do
        {
            valid_spawn = true;
            
            spawn_pos = new Vector3(
                Random.Range(bound1Pos.x, bound2Pos.x),
                Random.Range(bound1Pos.y, bound2Pos.y),
                Random.Range(bound1Pos.z, bound2Pos.z));

            if (Vector3.Distance(prev_spawn, spawn_pos) < DistanceFromPreviousSpawn)
            {
                valid_spawn = false;
            }

            // Make sure objects are spawned right next to where the players spawn
            foreach (var player in players)
            {
                Vector3 player_pos = new Vector3(
                    player.transform.position.x,
                    spawn_pos.y,
                    player.transform.position.z);
                if (Vector3.Distance(player_pos, spawn_pos) < DistanceFromPlayer)
                {
                    valid_spawn = false;
                    break;
                }
            }
        }
        while (!valid_spawn);

        prev_spawn = spawn_pos;
        return spawn_pos;
    }

    private IEnumerator SpawningTimer()
    {
        while (enabled)
        {
            SpawnObject(GetRandomSpawn());
            yield return new WaitForSeconds(Random.Range(MinSpawnTime, MaxSpawnTime));
        }
    }

    public void SpawnObject(Vector3 randomPos)
    {
        GameObject selected_object = pooled_spawnables[Random.Range(0, pooled_spawnables.Count)];
        pooled_spawnables.Remove(selected_object);
        if (pooled_spawnables.Count == 0)
        {
            GenerateSpawnablesPool();
        }

        selected_object.transform.position = randomPos;
        selected_object.SetActive(true);
    }
}
