using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public Poolable enemyPrefab;
    public float spawnInterval = 5f;
    public float randomFactor = 1f;
    
    public int instanceIdToCap;
    public int maxAliveAtSameTime = 10;
    
    private float timer;
    public bool canSpawnFromDifficulty;

    private void Start()
    {
        timer = 0f - (randomFactor * Random.value);
    }

    private void Update()
    {
        if (canSpawnFromDifficulty == false)
        {
            return;
        }
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f - (randomFactor * Random.value);
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        if (enemyCollection.Count >= 10 || AliveInstanceCounter.Count(instanceIdToCap) >= maxAliveAtSameTime)
        {
            return;
        }
        Vector3 spawnPoint = nextSpawnPoint();
        enemyPrefab.InstantiateFromPool(spawnPoint);
    }
}