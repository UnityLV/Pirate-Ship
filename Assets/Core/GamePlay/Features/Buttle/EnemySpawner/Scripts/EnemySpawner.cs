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
        int loop = bossSpawner != null ? Mathf.Max(1, bossSpawner.CurrentLoop) : 1;
        // Scale global and per-type alive caps on NG+ loops so waves grow denser like Frantic Frigates
        int maxGlobalAlive = Mathf.Min(30, 10 + (loop - 1) * 5);
        int effectiveTypeCap = Mathf.Min(maxAliveAtSameTime + 6, maxAliveAtSameTime + (loop - 1));
        if (enemyCollection.Count >= maxGlobalAlive || AliveInstanceCounter.Count(instanceIdToCap) >= effectiveTypeCap)
        {
            return;
        }
        Vector3 spawnPoint = nextSpawnPoint();
        Poolable instance = enemyPrefab.InstantiateFromPool(spawnPoint);
        if (instance != null && instance.TryGetComponent(out Health health))
        {
            float hpMultiplier = loop > 1 ? 1f + 0.2f * (loop - 1) : 1f;
            health.ApplyMaxHealthMultiplier(hpMultiplier);
        }
    }
}