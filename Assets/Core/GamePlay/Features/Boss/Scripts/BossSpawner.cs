using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public int LastSpawnedBossId;

    public Boss[] bosses;

    public int nextBossIndex;

    public Boss Spawn()
    {
        if (nextBossIndex == bosses.Length) nextBossIndex = 0;
        LastSpawnedBossId = nextBossIndex++;
        return Instantiate(bosses[LastSpawnedBossId], spawnPoints.bossSpawnPoint + (Vector3)(Vector2)Camera.main.transform.position, Quaternion.identity);
    }
}