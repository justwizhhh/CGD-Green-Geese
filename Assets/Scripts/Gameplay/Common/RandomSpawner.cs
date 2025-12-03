using System.Collections;
using System.Collections.Generic;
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

    [Space(10)]
    public GameObject bound1;
    public GameObject bound2;
    private Vector3 bound1Pos;
    private Vector3 bound2Pos;

    private Vector3 prev_spawn;
    private List<GameObject> pooled_spawnables = new List<GameObject>();

    void Start()
    {
        //get position of the 2 bounds
        bound1Pos = bound1.transform.position;
        bound2Pos = bound2.transform.position;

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

        // Only use a position that is far enough away from the previous one, to cover more area more efficiently
        while (Vector3.Distance(prev_spawn, spawn_pos) < DistanceFromPreviousSpawn)
        {
            spawn_pos = new Vector3(
                Random.Range(bound1Pos.x, bound2Pos.x),
                Random.Range(bound1Pos.y, bound2Pos.y),
                Random.Range(bound1Pos.z, bound2Pos.z));
        }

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
