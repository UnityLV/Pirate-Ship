using System;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float spawnRate = 5f;
    private void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), spawnRate, spawnRate);
    }

    private void SpawnEnemy()
    {
        
    }
}