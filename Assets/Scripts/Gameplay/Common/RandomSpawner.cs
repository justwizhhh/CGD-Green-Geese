using NUnit.Framework;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RandomSpawner : MonoBehaviour
{
    public List<GameObject> Spawnables = new List<GameObject>();
    public GameObject single;
    public GameObject bound1;
    public GameObject bound2;
    private Vector3 bound1Pos;
    private Vector3 bound2Pos;
    private int index;
    //private Vector3 randomPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bound1Pos = bound1.transform.position;
        bound2Pos = bound2.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SpawnObject(new Vector3(Random.Range(bound1Pos.x, bound2Pos.x), Random.Range(bound1Pos.y, bound2Pos.y), Random.Range(bound1Pos.z, bound2Pos.z)));
        }
    }
    private void SpawnObject(Vector3 randomPos)
    {
        index = Random.Range(0, Spawnables.Count);
        Instantiate(Spawnables[index], randomPos, Quaternion.identity).transform.SetPositionAndRotation(randomPos, Quaternion.identity);
    }
}
