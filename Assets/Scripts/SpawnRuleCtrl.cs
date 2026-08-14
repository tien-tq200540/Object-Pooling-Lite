using System.Collections.Generic;
using UnityEngine;

public class SpawnRuleCtrl : MonoBehaviour
{
    [Header("Spawn Datas")]
    [SerializeField] private Spawner spawner;
    [SerializeField] private List<Transform> prefabs = new();

    [Header("Spawn Time Control")]
    [SerializeField] private float maxTimeToSpawn = 0.25f;

    [Header("Spawn Position Control")]
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float heightY = 6f;
    private Vector2 spawnPos = Vector2.zero;

    private void Awake()
    {
        spawner = GetComponentInParent<Spawner>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(Spawn), maxTimeToSpawn, maxTimeToSpawn);
    }

    private void Spawn()
    {
        //Random position
        spawnPos.x = Random.Range(minX, maxX);
        spawnPos.y = heightY;

        //Spawn object
        Transform newObj = spawner.Spawn(prefabs[0]);
        newObj.SetPositionAndRotation(spawnPos, Quaternion.identity);
    }
}
