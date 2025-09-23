using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Enemy enemyPrefab;
    public float spawnRate = 5f;
    private void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), spawnRate, spawnRate);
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