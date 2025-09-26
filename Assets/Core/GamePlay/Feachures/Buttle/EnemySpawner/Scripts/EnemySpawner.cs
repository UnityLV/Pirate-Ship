using System;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public Enemy enemyPrefab;
    public float spawnInterval = 5f;
    public float randomFactor = 1f;
    private float timer;

    private void Start()
    {
        timer = 0f - (randomFactor * Random.value);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f - (randomFactor * Random.value);
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        if (enemyCollection.Count > 10)
        {
            return;
        }
        Vector3 spawnPoint = nextSpawnPoint();
        Instantiate(enemyPrefab, spawnPoint, Quaternion.identity);
    }
}