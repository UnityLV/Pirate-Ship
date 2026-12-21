using NaughtyAttributes;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// debug helper that periodically drops coins around origin
/// </summary>
public class CoinsDebug : MonoBehaviour
{
    public CoinDropOnDeath coinDropOnDeath;
    public float spawnInterval = 2f;
    public float distance = 10;
    private float timer;
    public bool edge = true;


    [Button]
    public void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
    }
    
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        Vector2 spawnPoint = ( edge ? Random.insideUnitCircle.normalized * distance : Random.insideUnitCircle * distance);
        transform.position = spawnPoint;
        coinDropOnDeath.Drop();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Vector3.zero, distance);
    }
}