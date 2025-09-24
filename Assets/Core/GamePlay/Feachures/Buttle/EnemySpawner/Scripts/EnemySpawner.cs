using System;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemySpawner : MonoBehaviour
{
    public Enemy enemyPrefab;
    public float spawnInterval = 5f;
    private float timer;
    
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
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