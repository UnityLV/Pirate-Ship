using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public Boss prefab;

    public Boss Spawn()
    {
        return Instantiate(prefab, spawnPoints.bossSpawnPoint, Quaternion.identity);
    }
}