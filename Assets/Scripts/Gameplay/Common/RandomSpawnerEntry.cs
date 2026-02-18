using UnityEngine;

[System.Serializable]
public struct RandomSpawnerEntry
{
    [SerializeReference]
    public GameObject Object;
    [SerializeReference]
    public float Duplicates;
}
