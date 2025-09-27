using UnityEngine;
using UnityEngine.Serialization;

public class BossSpawner : MonoBehaviour
{
    public Boss[] bosses;

    public int nextBossIndex;

    public Boss Spawn()
    {
        if (nextBossIndex == bosses.Length) nextBossIndex = 0;
        return Instantiate(bosses[nextBossIndex++], spawnPoints.bossSpawnPoint, Quaternion.identity);
    }
}