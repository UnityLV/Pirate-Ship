using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// spawns pooled enemies on a jittered interval when difficulty allows and caps aren't hit
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    public Poolable enemyPrefab;
    public float spawnInterval = 5f;
    public float randomFactor = 1f;
    
    public int instanceIdToCap;
    public int maxAliveAtSameTime = 10;
    [Tooltip("Minimum NG+ loop number before this spawner activates (1 = always)")]
    public int minLoop = 1;
    
    private float timer;
    public bool canSpawnFromDifficulty;

    // negative start staggers spawners so they don't all fire together
    private void Start()
    {
        timer = 0f - (randomFactor * Random.value);
    }

    private void Update()
    {
        int loop = bossSpawner != null ? bossSpawner.CurrentLoop : 1;
        if (canSpawnFromDifficulty == false || loop < minLoop)
        {
            return;
        }
        timer += Time.deltaTime;
        float effectiveInterval = loop > 1 ? Mathf.Max(0.8f, spawnInterval / (1f + 0.2f * (loop - 1))) : spawnInterval;
        if (timer >= effectiveInterval)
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
        Poolable instance = enemyPrefab.InstantiateFromPool(spawnPoint);
        int loop = bossSpawner != null ? bossSpawner.CurrentLoop : 1;
        if (instance != null && instance.TryGetComponent(out Health health))
        {
            float hpMultiplier = loop > 1 ? 1f + 0.2f * (loop - 1) : 1f;
            health.ApplyMaxHealthMultiplier(hpMultiplier);
        }
    }
}