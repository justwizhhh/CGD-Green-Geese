using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomSpawner : MonoBehaviour
{
    // -----------------------------
    //
    // Spawns in different player nodes at random positions in the search phase arenas of the game
    //
    // -----------------------------

    [Tooltip("What objects can the spawner instantiate, and how many duplicates can be pooled of each?")]
    public List<RandomSpawnerEntry> Spawnables = new List<RandomSpawnerEntry>();
    public float MinSpawnTime;
    public float MaxSpawnTime;

    [Space(10)]
    [Tooltip("How many objects does the search arena come pre-installed with?")]
    public int PhaseStartObjectsCount;
    [Tooltip("When an object is spawned, how far should it be from the previously-spawned object?")]
    public float DistanceFromPreviousSpawn;
    [Tooltip("When an object is spawned, how far should it be from the player(s)?")]
    public float DistanceFromPlayer;
    [Tooltip("How big of a radius should the script check when scanning for overlapping foreground colliders?")]
    public float CollisionCheckRadius;
    public float CollisionAngleMax;
    public float ObjectColCheckRadius;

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
        bound1Pos = bound1.transform.position;
        bound2Pos = bound2.transform.position;

        players = FindObjectsByType<PlayerController>(FindObjectsSortMode.InstanceID).ToList();
        GenerateSpawnablesPool();

        // Fill up the search arena with pre-instantiated nodes before the players load in
        for (int i = 0; i < PhaseStartObjectsCount; i++)
        {
            SpawnObject(GetRandomSpawn());
        }

        StartCoroutine(SpawningTimer());
    }

    private void GenerateSpawnablesPool()
    {
        // Create a pool of preinstantiated objects, along with optional duplicates for more controlled object variety
        foreach (RandomSpawnerEntry obj in Spawnables)
        {
            float total_duplicates = Mathf.FloorToInt(obj.Duplicates);
            float random_chance = obj.Duplicates - total_duplicates;

            Quaternion random_rot = Quaternion.Euler(Random.Range(0, 360), Random.Range(0, 360), Random.Range(0, 360));

            // Pool all duplicates for an object that are 100% sure to be spawned in
            for (int i = 0; i < total_duplicates; i++)
            {
                GameObject new_object = Instantiate(obj.Object, Vector3.zero, random_rot);
                new_object.SetActive(false);
                pooled_spawnables.Add(new_object);
            }

            // Randomly pool another duplicate based on the excess decimal value
            if (random_chance != 0.0f)
            {
                float random = Random.Range(0.0f, 1.0f);
                if (random <= random_chance)
                {
                    GameObject new_object = Instantiate(obj.Object, Vector3.zero, random_rot);
                    new_object.SetActive(false);
                    pooled_spawnables.Add(new_object);
                }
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

            // Make sure the object does not spawn inside of a piece of foreground
            if (Physics.CheckSphere(spawn_pos, CollisionCheckRadius))
            {
                valid_spawn = false;
            }

            // Check for specific object types to make sure they are not spawning right above them
            RaycastHit[] obj_check = Physics.SphereCastAll(spawn_pos, ObjectColCheckRadius, Vector3.down);
            foreach (var hit in obj_check)
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Foreground"))
                {
                    if (hit.collider.gameObject.GetComponent<JumpPad>())
                    {
                        valid_spawn = false;
                    }

                    break;
                }
            }

            // Check if the floor below the object is flat ground or not
            bool foreground_found = false;
            RaycastHit[] ground_check = Physics.RaycastAll(spawn_pos, Vector3.down);
            foreach (var hit in ground_check)
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Foreground"))
                {
                    foreground_found = true;
                    if (Vector3.Angle(Vector3.up, hit.normal) >= CollisionAngleMax + 1)
                    {
                        valid_spawn = false;
                    }

                    break;
                }
            }

            if (!foreground_found)
            {
                valid_spawn = false;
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

        float random_angle = Random.Range(0, 360);

        Vector3 original_rotation = selected_object.transform.eulerAngles;

        selected_object.transform.position = randomPos;
        selected_object.transform.eulerAngles = new Vector3(original_rotation.x, random_angle, original_rotation.z);
        selected_object.SetActive(true);
    }
}
